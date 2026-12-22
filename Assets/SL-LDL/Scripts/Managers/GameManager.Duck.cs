using System.Collections;
using UnityEngine;

public partial class GameManager
{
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
            while (AudioManager.Instance != null && AudioManager.Instance.IsDuckSoundPlaying) yield return null;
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
