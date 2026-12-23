using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] internal SocketIOManager socketManager;
    [SerializeField] internal UIManager uiManager;
    [SerializeField] private PopupManager popupManager;
    [SerializeField] private SlotView slotView;

    [Header("Spin Settings")]
    [SerializeField] private float normalSpinDuration = 3.5f;
    [SerializeField] private float turboSpinDuration = 2.0f;
    [SerializeField] private float quickSpinCycleDuration = 0.8f;

    [SerializeField] private double WinThreshold = 5.0;

    internal GameConfig gameConfig;
    internal PlayerData playerData;
    internal SpinResult lastResult;

    internal GameState currentState;
    internal SpinSpeed currentSpinSpeed;

    internal int currentBetIndex;
    internal double currentBetAmount;

    internal bool isAutoPlaying;
    internal int autoPlayTotalRounds;
    internal int autoPlayRemainingRounds;

    internal bool isInitialized;
    internal bool initializationFailed;

    private Coroutine spinCoroutine;
    private bool stopRequested;
    private bool waitingForSpecialWin;
    internal bool IsSpecialWinPending => waitingForSpecialWin;

    [Header("Free Games")]
    [SerializeField] private float freeSpinDelay = 0.5f;
    internal bool isInFreeSpins;
    private bool waitingForFreeSpinStart;
    private double freeGamesTriggerWin;
    private double freeGamesFeatureWin;
    private bool resumeAutoPlayAfterFreeGames;
    private int savedAutoPlayTotalRounds;
    private int savedAutoPlayRemainingRounds;
    [SerializeField] private float retriggerPanelDuration = 2f;
    private int freeGamesLastTotalSpins;
    private int freeSpinRetryCount;
    private const int MaxFreeSpinRetries = 3;

    #region Initialization

    private void Start()
    {
        if (uiManager != null)
        {
            WinThreshold = uiManager.BigWinThreshold;
        }
        currentState = GameState.Initializing;
        currentSpinSpeed = SpinSpeed.Normal;
        isInitialized = false;
        initializationFailed = false;
    }

    internal void OnInitDataReceived(GameConfig config, PlayerData player, List<List<int>> initialMatrix)
    {
        gameConfig = config;
        playerData = player;
        currentBetIndex = playerData.currentBetIndex;
        UpdateBetAmount();
        ResetFreeGamesState();

        if (initialMatrix != null && slotView != null)
        {
            slotView.SetInitialMatrix(initialMatrix);
        }

        isInitialized = true;
        currentState = GameState.Idle;

        uiManager.OnGameInitialized();
    }

    #endregion

    #region Bet Management

    internal void IncreaseBet()
    {
        if (currentState != GameState.Idle || isAutoPlaying || isInFreeSpins) return;
        if (gameConfig == null || gameConfig.availableBets == null || gameConfig.availableBets.Count == 0) return;

        int maxIndex = gameConfig.availableBets.Count - 1;
        int nextIndex = currentBetIndex + 1;
        if (nextIndex > maxIndex)
        {
            nextIndex = 0;
        }

        if (nextIndex == maxIndex)
        {
            AudioManager.Instance?.PlayMaxBetReached();
        }
        else
        {
            AudioManager.Instance?.PlayBetPlusMinus();
        }

        SetBetIndex(nextIndex);
    }

    internal void DecreaseBet()
    {
        if (currentState != GameState.Idle || isAutoPlaying || isInFreeSpins) return;
        if (gameConfig == null || gameConfig.availableBets == null || gameConfig.availableBets.Count == 0) return;

        int maxIndex = gameConfig.availableBets.Count - 1;
        int nextIndex = currentBetIndex - 1;
        if (nextIndex < 0)
        {
            nextIndex = maxIndex;
        }

        if (nextIndex == maxIndex)
        {
            AudioManager.Instance?.PlayMaxBetReached();
        }
        else
        {
            AudioManager.Instance?.PlayBetPlusMinus();
        }

        SetBetIndex(nextIndex);
    }

    internal void SetBetIndex(int index)
    {
        currentBetIndex = index;
        UpdateBetAmount();
        uiManager.UpdateBetDisplay();
        if (slotView != null) slotView.OnBetChanged();
    }

    private void UpdateBetAmount()
    {
        currentBetAmount = gameConfig.availableBets[currentBetIndex];
    }

    #endregion

    #region Spin Control
    
    internal void RequestSpin()
    {
        if (currentState != GameState.Idle) return;
        if (!socketManager.isConnected) return;

        double totalPay = GetTotalPay();
        if (playerData.balance < totalPay)
        {
            if (popupManager != null)
            {
                popupManager.ShowInsufficientFundsError();
            }
            return;
        }

        StartSpin();
    }

    internal void RequestStop()
    {
        if (currentState == GameState.Spinning)
        {
            if (isAutoPlaying)
            {
                StopAutoPlay();
            }
            else
            {
                stopRequested = true;
                uiManager.DisableSpinButtonDuringStop();
            }
        }
    }

    internal void OnSpinFailed(bool refundBet)
    {
        if (currentState != GameState.Spinning || lastResult != null) return;

        if (isInFreeSpins)
        {
            if (spinCoroutine != null) { StopCoroutine(spinCoroutine); spinCoroutine = null; }
            if (slotView != null) slotView.CancelSpin();
            currentState = GameState.FreeSpinMode;
            freeSpinRetryCount++;
            if (freeSpinRetryCount > MaxFreeSpinRetries)
            {
                AbortFreeGames("Free Games could not continue. Please try again.");
                return;
            }
            StartCoroutine(RetryFreeSpin());
            return;
        }

        if (spinCoroutine != null) { StopCoroutine(spinCoroutine); spinCoroutine = null; }
        if (slotView != null) slotView.CancelSpin();

        if (refundBet && playerData != null) playerData.balance += GetTotalPay();

        currentState = GameState.Idle;
        if (isAutoPlaying) StopAutoPlay();
        uiManager.OnSpinCompleted(null);
    }

    private void StartSpin()
    {
        if (lastResult != null)
        {
            ProcessSpinResult();
        }

        lastResult = null;
        currentState = GameState.Spinning;
        stopRequested = false;

        if (!isInFreeSpins)
        {
            playerData.balance -= GetTotalPay();
            if (playerData.balance < 0) playerData.balance = 0;
        }

        uiManager.OnSpinStarted();

        if (slotView != null)
        {
            slotView.StartSpin();
        }

        socketManager.SendSpinRequest(currentBetIndex);

        if (spinCoroutine != null)
            StopCoroutine(spinCoroutine);
        spinCoroutine = StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        float elapsed = 0f;

        while (elapsed < GetSpinDuration() && !stopRequested)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (stopRequested)
        {
            yield return new WaitForSeconds(0.5f);
        }

        while (lastResult == null)
        {
            yield return null;
        }

        currentState = GameState.Stopping;

        if (slotView != null && lastResult.resultMatrix != null)
        {
            if (currentSpinSpeed == SpinSpeed.QuickSpin || stopRequested)
            {
                slotView.QuickStop(lastResult.resultMatrix, OnReelsStoppedComplete);
            }
            else if (currentSpinSpeed == SpinSpeed.Turbo)
            {
                slotView.StopSpin(lastResult.resultMatrix, OnReelsStoppedComplete, isTurbo: true);
            }
            else
            {
                slotView.StopSpin(lastResult.resultMatrix, OnReelsStoppedComplete, isTurbo: false);
            }
        }
        else
        {
            OnReelsStoppedComplete();
        }
    }

    private void OnReelsStoppedComplete()
    {
        if (lastResult != null)
        {
            double reelStopBalance = lastResult.playerData != null ? lastResult.playerData.balance : 0;

            playerData = new PlayerData
            {
                balance = reelStopBalance,
                currentBetIndex = lastResult.playerData != null ? lastResult.playerData.currentBetIndex : currentBetIndex
            };
        }

        if (useDuckFeatures && lastResult != null && TryHandleDuckSpin()) return;

        if (lastResult != null && (isInFreeSpins || (lastResult.freeSpinData != null && lastResult.freeSpinData.isTriggered)))
        {
            HandleFreeGamesSpinStopped();
            return;
        }

        double bet = currentBetAmount > 0 ? currentBetAmount : 0.01;
        double winVal = lastResult != null ? (lastResult.grandTotalWin > 0 ? lastResult.grandTotalWin : lastResult.winAmount) : 0;
        double multiplier = bet > 0 ? (winVal / bet) : 0;


        if (lastResult != null && winVal > 0)
        {
            if (multiplier >= WinThreshold)
            {
                uiManager.DisableControlsDuringWinAnimation();
                currentState = GameState.Idle;
                waitingForSpecialWin = true;
                StartCoroutine(TriggerWinPopupWithDelay(0.3f, lastResult));
                if (lastResult.winLines != null && lastResult.winLines.Count > 0 && slotView != null)
                {
                    slotView.ShowWinLineAnimation(lastResult.winLines, OnWinAnimationComplete);
                }
                else
                {
                    OnWinAnimationComplete();
                }
            }
            else
            {
                uiManager.OnSpinStopping(lastResult);
                uiManager.EnableControlsAfterWinAnimation();
                uiManager.OnSpinCompleted(lastResult);
                currentState = GameState.Idle;
                if (lastResult.winLines != null && lastResult.winLines.Count > 0 && slotView != null)
                {
                    slotView.ShowWinLineAnimation(lastResult.winLines, OnWinAnimationComplete);
                }
                else
                {
                    OnWinAnimationComplete();
                }
            }
        }
        else
        {
            uiManager.OnSpinStopping(lastResult);
            currentState = GameState.Idle;
            OnWinAnimationComplete();
        }
    }

    private IEnumerator TriggerWinPopupWithDelay(float delay, SpinResult result)
    {
        if (result == null) yield break;
        double bet = currentBetAmount > 0 ? currentBetAmount : 0.01;
        double winVal = result.grandTotalWin > 0 ? result.grandTotalWin : result.winAmount;
        double multiplier = bet > 0 ? (winVal / bet) : 0;

        if (multiplier < WinThreshold)
        {
            waitingForSpecialWin = false;
            yield break;
        }

        waitingForSpecialWin = true;

        if (delay > 0)
        {
            yield return new WaitForSeconds(delay);
        }

        uiManager.TriggerBigWinPopup(result, () =>
        {
            waitingForSpecialWin = false;
        });
    }

    private void OnWinAnimationComplete()
    {
        if (lastResult != null)
        {
            double bet = currentBetAmount > 0 ? currentBetAmount : 0.01;
            double winVal = lastResult.grandTotalWin > 0 ? lastResult.grandTotalWin : lastResult.winAmount;
            double multiplier = bet > 0 ? (winVal / bet) : 0;

            if (multiplier >= WinThreshold)
            {
                uiManager.OnSpinStopping(lastResult);
            }
        }

        StartCoroutine(ProcessSpecialFeaturesAfterWin());
    }

    private IEnumerator ProcessSpecialFeaturesAfterWin()
    {
        while (waitingForSpecialWin || uiManager.IsSpecialWinActive)
        {
            yield return null;
        }

        ResumeAfterSpecialFeature();
    }


    private void ResumeAfterSpecialFeature()
    {
        if (isAutoPlaying)
        {
            StartCoroutine(DelayBeforeNextRound());
        }
        else
        {
            ProcessSpinResult();
        }
    }

    private IEnumerator DelayBeforeNextRound()
    {
        float delayTime = currentSpinSpeed == SpinSpeed.QuickSpin ? 0.3f : 0.5f;
        yield return new WaitForSeconds(delayTime);

        while (waitingForSpecialWin || uiManager.IsSpecialWinActive)
        {
            yield return null;
        }

        ProcessSpinResult();
    }

    private float GetSpinDuration()
    {
        return currentSpinSpeed switch
        {
            SpinSpeed.Normal => normalSpinDuration,
            SpinSpeed.Turbo => turboSpinDuration,
            SpinSpeed.QuickSpin => quickSpinCycleDuration,
            _ => normalSpinDuration
        };
    }

    internal void OnSpinResultReceived(SpinResult result)
    {
        lastResult = result;

        if (isInFreeSpins) freeSpinRetryCount = 0;

        if (isInFreeSpins && !waitingForFreeSpinStart && uiManager != null)
        {
            int shownRemaining = result.serverSpinsRemaining;
            if (result.isRetriggered)
            {
                int added = result.serverTotalSpins - freeGamesLastTotalSpins;
                if (added <= 0) added = 1;
                shownRemaining -= added;
            }
            uiManager.UpdateFreeGamesCounter(shownRemaining);
        }
    }

    private void ProcessSpinResult()
    {
        playerData = lastResult.playerData;

        uiManager.OnSpinCompleted(lastResult);

        lastResult = null;

        if (isAutoPlaying)
        {
            if (autoPlayTotalRounds != -1)
            {
                autoPlayRemainingRounds--;
            }

            uiManager.UpdateAutoPlayCount();

            if (autoPlayTotalRounds != -1 && autoPlayRemainingRounds <= 0)
            {
                currentState = GameState.Idle;
                StopAutoPlay();
            }
            else
            {
                double totalPay = GetTotalPay();
                if (playerData.balance < totalPay)
                {
                    currentState = GameState.Idle;
                    StopAutoPlay();
                    if (popupManager != null) popupManager.ShowInsufficientFundsError();
                }
                else
                {
                    currentState = GameState.Idle;
                    RequestSpin();
                }
            }
        }
        else
        {
            currentState = GameState.Idle;
        }
    }

    #endregion

    #region Free Games

    private void HandleFreeGamesSpinStopped()
    {
        bool isTrigger = !isInFreeSpins;
        currentState = GameState.FreeSpinMode;

        if (isTrigger)
        {
            isInFreeSpins = true;
            waitingForFreeSpinStart = true;
            freeGamesFeatureWin = 0;

            if (isAutoPlaying)
            {
                resumeAutoPlayAfterFreeGames = true;
                savedAutoPlayTotalRounds = autoPlayTotalRounds;
                savedAutoPlayRemainingRounds = autoPlayRemainingRounds;
                isAutoPlaying = false;
            }
        }

        StartCoroutine(FreeGamesAfterSpin(lastResult, isTrigger));
    }

    private IEnumerator FreeGamesAfterSpin(SpinResult result, bool isTrigger)
    {
        double spinWin = result.grandTotalWin > 0 ? result.grandTotalWin : result.winAmount;
        if (isTrigger) freeGamesTriggerWin = spinWin;

        double shownWin = isTrigger ? freeGamesTriggerWin : freeGamesTriggerWin + result.serverTotalRoundWin;
        uiManager.OnFreeGamesSpinStopped(shownWin);

        // 3+ scatters (trigger or retrigger): only the scatter ring sound, no win sound
        bool scatterTriggerSpin = isTrigger || result.isRetriggered;
        if (scatterTriggerSpin) AudioManager.Instance?.PlayScatterRing();

        bool animDone = true;
        if (result.winLines != null && result.winLines.Count > 0 && slotView != null)
        {
            animDone = false;
            slotView.ShowWinLineAnimation(result.winLines, () => animDone = true, !scatterTriggerSpin);
        }
        while (!animDone) yield return null;

        if (result.playerData != null) playerData = result.playerData;
        lastResult = null;

        if (isTrigger)
        {
            int spins = result.serverTotalSpins > 0 ? result.serverTotalSpins : result.serverSpinsRemaining;
            freeGamesLastTotalSpins = result.serverTotalSpins;
            uiManager.ShowFreeGamesIntro(spins);
            yield break;
        }

        if (result.isRetriggered)
        {
            int added = result.serverTotalSpins - freeGamesLastTotalSpins;
            if (added <= 0) added = 1;
            uiManager.ShowFreeGamesRetrigger(added);
            uiManager.UpdateFreeGamesCounter(result.serverSpinsRemaining);
            yield return new WaitForSeconds(retriggerPanelDuration);
            uiManager.HideFreeGamesRetrigger();
        }
        if (result.serverTotalSpins > 0) freeGamesLastTotalSpins = result.serverTotalSpins;

        if (result.isRoundOver || result.serverSpinsRemaining <= 0 || result.totalBetAmount > 0)
        {
            if (result.totalBetAmount > 0)
                Debug.LogWarning("[FG] Paid spin received during Free Games - ending the round.");
            freeGamesFeatureWin = result.serverTotalRoundWin;
            uiManager.ShowFreeGamesEnd(freeGamesTriggerWin, freeGamesFeatureWin, freeGamesTriggerWin + freeGamesFeatureWin);
            yield break;
        }

        yield return new WaitForSeconds(freeSpinDelay);
        StartFreeSpin();
    }

    // Called by UIManager after the START button + fade-in
    internal void BeginFreeSpins()
    {
        if (!isInFreeSpins || !waitingForFreeSpinStart) return;
        waitingForFreeSpinStart = false;
        StartFreeSpin();
    }

    private void StartFreeSpin()
    {
        if (!isInFreeSpins || waitingForFreeSpinStart) return;
        if (!socketManager.isConnected)
        {
            freeSpinRetryCount++;
            if (freeSpinRetryCount > MaxFreeSpinRetries)
            {
                AbortFreeGames(null);
                return;
            }
            StartCoroutine(RetryFreeSpin());
            return;
        }
        if (useDuckFeatures) DuckBeforeFreeSpin();
        currentState = GameState.Idle;
        StartSpin();
    }

    private IEnumerator RetryFreeSpin()
    {
        yield return new WaitForSeconds(1f);
        StartFreeSpin();
    }

    // Clears all Free Games state (used on game:init and on abort)
    private void ResetFreeGamesState()
    {
        if (useDuckFeatures) DuckReset();
        bool wasInFreeGames = isInFreeSpins || waitingForFreeSpinStart;

        isInFreeSpins = false;
        waitingForFreeSpinStart = false;
        freeGamesTriggerWin = 0;
        freeGamesFeatureWin = 0;
        freeGamesLastTotalSpins = 0;
        freeSpinRetryCount = 0;
        resumeAutoPlayAfterFreeGames = false;

        if (wasInFreeGames)
        {
            StopAllCoroutines();
            spinCoroutine = null;
            lastResult = null;
            if (slotView != null) slotView.CancelSpin();
            if (uiManager != null) uiManager.ResetFreeGamesUI();
        }
    }

    private void AbortFreeGames(string errorMessage)
    {
        ResetFreeGamesState();
        currentState = GameState.Idle;
        if (!string.IsNullOrEmpty(errorMessage) && popupManager != null)
            popupManager.ShowServerError(errorMessage);
    }

    // Called by UIManager after the TAKE button + fade-out
    internal void FinishFreeGames()
    {
        isInFreeSpins = false;
        waitingForFreeSpinStart = false;
        currentState = GameState.Idle;

        if (useDuckFeatures) DuckEndFreeSpins();
        double freeGamesTotalWin = freeGamesTriggerWin + freeGamesFeatureWin;
        uiManager.OnFreeGamesFinished(freeGamesTotalWin);
        ResumeAfterFreeGamesBigWin();
    }

    private void ResumeAfterFreeGamesBigWin()
    {
        if (resumeAutoPlayAfterFreeGames)
        {
            resumeAutoPlayAfterFreeGames = false;
            autoPlayTotalRounds = savedAutoPlayTotalRounds;
            autoPlayRemainingRounds = savedAutoPlayRemainingRounds;
            if (autoPlayTotalRounds != -1) autoPlayRemainingRounds--;

            bool hasRoundsLeft = autoPlayTotalRounds == -1 || autoPlayRemainingRounds > 0;
            if (hasRoundsLeft && playerData.balance < GetTotalPay())
            {
                if (popupManager != null) popupManager.ShowInsufficientFundsError();
            }
            else if (hasRoundsLeft && socketManager.isConnected)
            {
                isAutoPlaying = true;
                uiManager.OnAutoPlayStarted();
                RequestSpin();
                if (currentState != GameState.Spinning) StopAutoPlay();
            }
        }
    }

    #endregion

    #region Spin Speed Control

    internal void SetSpinSpeed(SpinSpeed speed)
    {
        currentSpinSpeed = speed;
    }

    #endregion

    #region Auto Play

    internal void StartAutoPlay(int rounds)
    {
        if (currentState != GameState.Idle) return;

        double totalPay = GetTotalPay();
        if (playerData.balance < totalPay)
        {
            if (popupManager != null) popupManager.ShowInsufficientFundsError();
            return;
        }

        isAutoPlaying = true;
        autoPlayTotalRounds = rounds;
        autoPlayRemainingRounds = rounds;

        uiManager.OnAutoPlayStarted();
        RequestSpin();
    }

    internal void StopAutoPlay()
    {
        isAutoPlaying = false;
        autoPlayRemainingRounds = 0;

        uiManager.OnAutoPlayStopped();
    }

    #endregion

    #region Connection Events

    internal void OnDisconnected()
    {
        if (spinCoroutine != null)
        {
            StopCoroutine(spinCoroutine);
            spinCoroutine = null;
        }

        if (isAutoPlaying)
        {
            StopAutoPlay();
        }

        currentState = GameState.Idle;
    }

    internal void ExitGame()
    {
        socketManager.CloseSocket();

    }

    #endregion

    #region Helper Methods

    internal double GetTotalPay()
    {
        double divisor = (gameConfig != null && gameConfig.paylineCount > 0) ? gameConfig.paylineCount : 25;
        return currentBetAmount * divisor;
    }

    internal bool IsSpinning()
    {
        return currentState == GameState.Spinning || currentState == GameState.Stopping;
    }

    #endregion

    [Header("Duck Features (OFF = old DAR Free Games)")]
    [SerializeField] private bool useDuckFeatures = true;
    [SerializeField] private float respinSpinDuration = 2f;
    [SerializeField] private float freeSpinsWonHold = 1.5f;
    [SerializeField] private float duckAutoPlayHold = 2f;
    [SerializeField] private float respinLandHold = 1f;

    internal bool UseDuckFeatures => useDuckFeatures;

    private Coroutine duckRoutine;
    private int duckTotalSpins;
    private int duckRemainingSpins;

    private bool TryHandleDuckSpin()
    {
        if (!isInFreeSpins && !lastResult.respinTriggered && !lastResult.freeSpinTriggered) return false;

        currentState = GameState.FreeSpinMode;
        duckRoutine = StartCoroutine(DuckSpin(lastResult));
        return true;
    }

    private IEnumerator DuckSpin(SpinResult result)
    {
        bool wasFree = isInFreeSpins;
        bool respin = result.respinTriggered && result.respinMatrix != null;
        int duckId = gameConfig.scatterSymbolId;
        double win = result.winAmount;
        var screen = result.resultMatrix;

        if (wasFree) freeGamesFeatureWin += win;
        uiManager.SetSpinStopButtonStates(isSpinningState: true, isInteractable: false);

        if (respin)
        {
            slotView.ShowDucks(screen, duckId);
            AudioManager.Instance?.PlayTwoDucks();
            yield return slotView.FlickerDims(result.heldBonusReels);
            slotView.ShowRespinStartLogo(gameConfig.freeGamesSpinsCount);
            float duckWaitEnd = Time.time + 3f;
            while (AudioManager.Instance != null && AudioManager.Instance.IsDuckSoundPlaying && Time.time < duckWaitEnd) yield return null;
            yield return slotView.RespinReels(result.respinMatrix, result.heldBonusReels, respinSpinDuration,
                false, slotView.ShowBonusRoundLogo);
            screen = result.respinMatrix;
            yield return new WaitForSeconds(respinLandHold);
        }

        if (respin || result.freeSpinTriggered || result.scatterWinAmount > 0)
            slotView.ShowDucks(screen, duckId);

        bool isTrigger = !wasFree && result.freeSpinTriggered;
        if (isTrigger)
        {
            freeGamesTriggerWin = win;
            freeGamesFeatureWin = 0;
            isInFreeSpins = true;
            waitingForFreeSpinStart = true;
            if (isAutoPlaying)
            {
                resumeAutoPlayAfterFreeGames = true;
                savedAutoPlayTotalRounds = autoPlayTotalRounds;
                savedAutoPlayRemainingRounds = autoPlayRemainingRounds;
                isAutoPlaying = false;
            }
        }

        uiManager.OnFreeGamesSpinStopped(wasFree || isTrigger ? freeGamesTriggerWin + freeGamesFeatureWin : win);

        if (result.freeSpinTriggered)
        {
            int added = wasFree ? result.freeSpinsRemaining - (duckRemainingSpins - 1) : result.freeSpinsRemaining;
            if (added <= 0) added = gameConfig.freeGamesSpinsCount;
            slotView.ShowFreeSpinsWonLogo(added);
            AudioManager.Instance?.PlayThreeDucks();
        }
        else if (!wasFree)
        {
            slotView.HideDims();
            slotView.ShowBaseLogo(win);
        }

        if (wasFree && win > 0) slotView.ShowBurst();
        if (!result.freeSpinTriggered && win > 0)
            AudioManager.Instance?.PlayWinLinePhase1Start();
        yield return slotView.PulseWinCells(result.winLines);
        if (wasFree && result.scatterWinAmount > 0 && result.baseWin <= 0) yield return new WaitForSeconds(1f);

        // Base game respin with no third duck
        if (!wasFree && !isTrigger)
        {
            if (isAutoPlaying) yield return new WaitForSeconds(duckAutoPlayHold);
            duckRoutine = null;
            ResumeAfterSpecialFeature();
            yield break;
        }

        if (result.freeSpinTriggered)
            yield return new WaitForSeconds(wasFree ? retriggerPanelDuration : freeSpinsWonHold);

        duckTotalSpins = result.freeSpinsTotal;
        duckRemainingSpins = result.freeSpinsRemaining;
        lastResult = null;
        duckRoutine = null;

        slotView.HideDims();

        if (isTrigger)
        {
            slotView.ShowFreeSpinsLeftLogo(duckRemainingSpins);
            uiManager.ShowDuckStart();
            yield break;
        }

        if (duckRemainingSpins <= 0)
        {
            slotView.ShowFreeSpinsTotalLogo(freeGamesFeatureWin);
            uiManager.ShowDuckTake();
            yield break;
        }

        slotView.ShowFreeSpinsLeftLogo(duckRemainingSpins);
        yield return new WaitForSeconds(freeSpinDelay);
        StartFreeSpin();
    }

    private void DuckBeforeFreeSpin()
    {
        slotView.ShowFreeSpinsLeftLogo(duckRemainingSpins - 1);
    }

    private void DuckEndFreeSpins()
    {
        AudioManager.Instance?.StopFreeGamesMusic();
        uiManager.SetDuckLights(false);
        slotView.HideBurst();
        slotView.ShowBaseLogo(0);
    }

    private void DuckReset()
    {
        AudioManager.Instance?.StopFreeGamesMusic();
        AudioManager.Instance?.StopDuckSound();
        if (duckRoutine != null) { StopCoroutine(duckRoutine); duckRoutine = null; }
        duckTotalSpins = 0;
        duckRemainingSpins = 0;
        if (uiManager != null) uiManager.SetDuckLights(false);
        if (slotView != null)
        {
            slotView.HideBurst();
            slotView.HideDims();
            slotView.ShowBaseLogo(0);
        }
    }
}
