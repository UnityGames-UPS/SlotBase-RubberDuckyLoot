using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public partial class SlotView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("Symbol Sprites - Assign by Name")]
    [SerializeField] private Sprite spriteBonus;       // 0
    [SerializeField] private Sprite spriteDouble;      // 1
    [SerializeField] private Sprite spriteRed7;        // 2
    [SerializeField] private Sprite spriteBell;        // 3
    [SerializeField] private Sprite spriteB3R;         // 4
    [SerializeField] private Sprite spriteB2R;         // 5
    [SerializeField] private Sprite spriteB1R;         // 6
    [SerializeField] private Sprite spriteWatermelon;  // 7
    [SerializeField] private Sprite spriteOrange;      // 8
    [SerializeField] private Sprite spritePlum;        // 9
    [SerializeField] private Sprite spriteCherry;      // 10

    private Sprite[] symbolSprites;

    [Header("Win Animation Sprite Arrays for All Icons")]
    [SerializeField] private List<Sprite> animSpritesBonus;       // 0
    [SerializeField] private List<Sprite> animSpritesDouble;      // 1
    [SerializeField] private List<Sprite> animSpritesRed7;        // 2
    [SerializeField] private List<Sprite> animSpritesBell;        // 3
    [SerializeField] private List<Sprite> animSpritesB3R;         // 4
    [SerializeField] private List<Sprite> animSpritesB2R;         // 5
    [SerializeField] private List<Sprite> animSpritesB1R;         // 6
    [SerializeField] private List<Sprite> animSpritesWatermelon;  // 7
    [SerializeField] private List<Sprite> animSpritesOrange;      // 8
    [SerializeField] private List<Sprite> animSpritesPlum;        // 9
    [SerializeField] private List<Sprite> animSpritesCherry;      // 10

    private List<Sprite>[] animationSpriteArrays;

    [Header("Reel Containers")]
    [SerializeField] private Transform[] reelTransforms;

    [Header("Reel Images - 14 images per reel")]
    [SerializeField] private List<ReelImages> reelImagesList;

    [Header("Reel Stop Y Positions")]
    [SerializeField] private float case1StopY = 160f;

    [Header("Spin Settings")]
    [SerializeField] private float symbolHeight = 100f;
    [SerializeField] private float spinSpeed = 2000f;
    [SerializeField] private float reelStartStagger = 0.08f;
    [SerializeField] private float reelStopStagger = 0.12f;
    [SerializeField] private int spinBufferCount = 11;

    [Header("Stop Animation Settings")]
    [SerializeField] private float stopOvershootDistance = 50f;
    [SerializeField] private float stopOvershootDuration = 0.20f;
    [SerializeField] private float stopSettleDuration = 0.30f;

    [Header("Quick Spin Settings")]
    [SerializeField] private float quickStopStagger = 0.06f;
    [SerializeField] private float quickStopOvershoot = 20f;
    [SerializeField] private float quickStopDuration = 0.2f;
    [SerializeField] private int minSpinCyclesBeforeStop = 3;


    [Header("Win Animation Settings")]
    [SerializeField] private float winSymbolLoopDuration = 1.2f;
    [Tooltip("Scale of the animated symbol image per symbol id (element 0 = id 0 ... element 10 = id 10). 1 = no change.")]
    [SerializeField] private float[] winAnimSymbolScale = { 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f };

    [Header("Win Sounds")]
    [Tooltip("Symbol ids that play the framed-symbol win sound when they are among the winning cells (0 Bonus, 1 Double)")]
    [SerializeField] private int[] framedSymbolIds = { 0, 1 };

    [Header("Static Symbol Win Pulse (fallback when a symbol has no win animation frames)")]
    [SerializeField] private float staticSymbolBoxScale = 0.7f;
    [SerializeField] private float staticPulseAmount = 1.08f;
    [SerializeField] private float staticPulseLegDuration = 0.5f;

    [Header("Phase 1 Total Win Presentation")]
    [SerializeField] private TMPro.TMP_Text phase1TotalWinText;

    [Header("Win Line Cycle")]
    [Tooltip("Line1..Line20 under Winlines, in order (element 0 = Line1)")]
    [SerializeField] private GameObject[] paylineObjects = new GameObject[20];
    [SerializeField] private TMPro.TMP_Text winLineTextUp;
    [SerializeField] private TMPro.TMP_Text winLineTextDown;
    [SerializeField] private float phase1Duration = 1.5f;
    [SerializeField] private float lineCycleDuration = 1f;
    [SerializeField] private int lineCycleCount = 2;

    [Header("Win Number Sprites (index in the TMP sprite asset)")]
    [Tooltip("Element 0 = sprite index for digit 0, element 9 = digit 9")]
    [SerializeField] private int[] winDigitSpriteIndex = { 5, 0, 1, 6, 2, 7, 8, 3, 9, 10 };
    [SerializeField] private int winDotSpriteIndex = 4;
    [SerializeField] private int winCommaSpriteIndex = 12;

    [Header("Win Animation Objects — Col 0..4  (each has 3 rows, contains ImageAnimation component)")]
    [SerializeField] private GameObject winAnimationParent;
    [Tooltip("GameObject references for win animations. Each should have an ImageAnimation component attached.")]
    [SerializeField] private ColumnOverlays[] winAnimationColumns = new ColumnOverlays[5];


    [Header("Win Border (base game win presentation)")]
    [Tooltip("If ON and Win Border Sprites has entries, wins show a pulsing border on the winning cells instead of symbol animations. Turn OFF to use the old symbol win animations.")]
    [SerializeField] private bool useWinBorders = true;
    [Tooltip("The border sprites (sq_1 to sq_4). One is picked at random for each win and used on all winning cells.")]
    [SerializeField] private Sprite[] winBorderSprites;
    [Tooltip("Name of the border child under each win cell (same name on all 15 cells)")]
    [SerializeField] private string winBorderChildName = "WinBorder";
    [Range(0f, 1f)]
    [SerializeField] private float winBorderMinAlpha = 0.35f;
    [Tooltip("Seconds for one dim or one brighten leg of the pulse")]
    [SerializeField] private float winBorderPulseLegDuration = 0.5f;

    private int currentWinBorderIndex = -1;

    [Header("Per-Line Win Presentation (borders per line + animated line win text)")]
    [Tooltip("If ON (and win borders are active), the line cycle shows each winning line with its own random border and the animated win text on that line's leftmost winning cell. OFF = the old line cycle.")]
    [SerializeField] private bool useLineWinPresentation = true;
    [Tooltip("ON = the total win text is shown at the start and end of the win presentation (old behaviour). Turn OFF for this game.")]
    [SerializeField] private bool showTotalWinAtPhase1 = true;
    [Tooltip("Seconds for the line win text to grow from nothing to full size")]
    [SerializeField] private float lineTextGrowDuration = 0.25f;
    [Tooltip("Seconds for the quick size pulse after growing")]
    [SerializeField] private float lineTextPulseDuration = 0.2f;
    [SerializeField] private float lineTextPulseScale = 1.15f;
    [Tooltip("Seconds for the rotate-and-shrink spiral at the end")]
    [SerializeField] private float lineTextSpiralDuration = 0.5f;
    [Tooltip("Full turns during the spiral (negative = other direction)")]
    [SerializeField] private float lineTextSpiralTurns = 1f;
    [Tooltip("ON = the line win text is moved onto the centre of the leftmost winning cell of the line. OFF = the texts stay where they are in the scene.")]
    [SerializeField] private bool snapLineTextToCell = true;
    [Tooltip("How many size pulses after the text has grown (each pulse takes Line Text Pulse Duration)")]
    [SerializeField] private int lineTextPulseCount = 2;

    [Header("Logo Texts (base game)")]
    [Tooltip("LT1: the normal text ('Choose number of points...'). Shown at start and when a spin begins.")]
    [SerializeField] private GameObject logoNormalText;
    [Tooltip("LT2: the win text ('You're a winner! You have won ...'). Shown when the base game spin wins.")]
    [SerializeField] private GameObject logoWinText;
    [Tooltip("The TMP text inside LT2 that shows the win amount (WinAmountTextLogo)")]
    [SerializeField] private TMPro.TMP_Text logoWinAmountText;

    [Header("Symbol Info Card")]
    [SerializeField] private SymbolInfoCard symbolInfoCard;

    [Header("Cylindrical Spin Effect Settings")]
    [SerializeField] private bool enableCylindricalEffect = true;
    [Tooltip("Optional parent RectTransform reference (e.g. reel viewport frame) to automatically measure visible half height from parent rect height.")]
    [SerializeField] private RectTransform visibleAreaRectTransform;
    [SerializeField] private float leftReelEdgeX = 70f;
    [SerializeField] private float rightReelEdgeX = -70f;
    [SerializeField] private float leftReelOuterX = 105f;
    [SerializeField] private float rightReelOuterX = -105f;
    [SerializeField] private float edgeScale = 0.94f;
    [SerializeField] private float outerScale = 0.90f;
    [SerializeField] private float visibleHalfHeight = 145f;
    [SerializeField] private float outerHalfHeight = 220f;
    [SerializeField] private float middleRowBoost = 1f;

    private float[] reelCurveIntensity = new float[3] { 1f, 1f, 1f };
    private Tween[] reelSettleCurveTweens = new Tween[3];
    private Coroutine cylindricalEffectCoroutine;


    private float middlePosition = 0f;

    private List<Tween> spinTweens = new List<Tween>();
    private List<Tween> winTweens = new List<Tween>();
    private List<int> reelCycleCount = new List<int>();
    private Coroutine winAnimationCoroutine;


    internal List<List<int>> currentDisplayMatrix;

    private bool isSpinning;

    #region Initialization

    private Dictionary<GameObject, Vector3> originalWinBoxLocalPositions;
    private Dictionary<GameObject, Vector3> winBoxBaseScales = new Dictionary<GameObject, Vector3>();

    private void CacheOriginalWinBoxPositions()
    {
        if (winAnimationColumns == null) return;
        if (originalWinBoxLocalPositions == null)
            originalWinBoxLocalPositions = new Dictionary<GameObject, Vector3>();
        else
            originalWinBoxLocalPositions.Clear();

        foreach (var colOverlay in winAnimationColumns)
        {
            if (colOverlay != null && colOverlay.rows != null)
            {
                foreach (var go in colOverlay.rows)
                {
                    if (go != null && !originalWinBoxLocalPositions.ContainsKey(go))
                    {
                        originalWinBoxLocalPositions[go] = go.transform.localPosition;
                    }
                }
            }
        }
    }

    private void ResetWinBoxPosition(GameObject go)
    {
        if (go == null) return;
        if (originalWinBoxLocalPositions != null && originalWinBoxLocalPositions.TryGetValue(go, out Vector3 origPos))
            go.transform.localPosition = origPos;
        if (winBoxBaseScales.TryGetValue(go, out Vector3 baseScale))
            go.transform.localScale = baseScale;
    }
    private void Awake()
    {
        BuildSymbolSpriteArray();
        InitializeReels();
    }
    private void Start()
    {
        if (symbolSprites == null || symbolSprites.Length == 0)
        {
            BuildSymbolSpriteArray();
        }

        CacheOriginalWinBoxPositions();
        DisableAllOverlays();
        SetupSymbolButtons();
        ShowLogoNormalText();
    }

    internal void DisableAllOverlays()
    {
        DisableColumns(winAnimationColumns);
        if (winAnimationParent) winAnimationParent.SetActive(false);
        HidePhase1TotalWinText(false);
        HideWinLineCycleVisuals();
        if (symbolInfoCard) symbolInfoCard.HideCard();
        ClearDuckVisuals();
        AudioManager.Instance?.StopReelSpinLoop();
        AudioManager.Instance?.StopWinSounds();
    }

    private void SetupSymbolButtons()
    {
        if (reelImagesList == null) return;
        for (int col = 0; col < reelImagesList.Count; col++)
        {
            var reel = reelImagesList[col];
            if (reel == null || reel.images == null) continue;
            int visibleStartIndex = 6;
            int rowCount = 3;
            for (int row = 0; row < rowCount; row++)
            {
                int imageIndex = visibleStartIndex + row;
                if (imageIndex < reel.images.Count && reel.images[imageIndex] != null)
                {
                    Image img = reel.images[imageIndex];
                    SymbolButtonHandler btnHandler = img.GetComponent<SymbolButtonHandler>();
                    if (btnHandler == null)
                    {
                        btnHandler = img.gameObject.AddComponent<SymbolButtonHandler>();
                    }
                    btnHandler.Init(col, row, this);
                }
            }
        }
    }

    internal void OnBetChanged()
    {
        if (symbolInfoCard != null && symbolInfoCard.gameObject.activeSelf)
        {
            symbolInfoCard.RefreshCard(gameManager);
        }
    }

    private Dictionary<Image, int> imageToSymbolIdMap = new Dictionary<Image, int>();

    private void SetImageSymbol(Image img, int symbolId)
    {
        if (img == null) return;
        img.sprite = GetSymbolSprite(symbolId);
        imageToSymbolIdMap[img] = symbolId;
    }

    internal void OnSymbolClicked(int col, int row, RectTransform symbolRect)
    {
        if (isSpinning)
        {
            if (symbolInfoCard != null) symbolInfoCard.HideCard();
            return;
        }

        if (col >= reelImagesList.Count) return;

        var reel = reelImagesList[col];
        if (reel == null || reel.images == null) return;

        float customYOffset = 0f;
        if (row == 0) customYOffset = -10f;
        else if (row == 2) customYOffset = 10f;

        int imageIndex = 6 + row;
        if (imageIndex < reel.images.Count && reel.images[imageIndex] != null)
        {
            Image clickedImage = reel.images[imageIndex];
            if (imageToSymbolIdMap.TryGetValue(clickedImage, out int symbolId))
            {
                if (symbolInfoCard != null)
                {
                    symbolInfoCard.ShowCard(symbolId, col, row, symbolRect, gameManager, customYOffset);
                }
                return;
            }
        }

        if (currentDisplayMatrix != null && col < currentDisplayMatrix.Count && row < currentDisplayMatrix[col].Count)
        {
            int fallbackId = currentDisplayMatrix[col][row];
            if (symbolInfoCard != null)
            {
                symbolInfoCard.ShowCard(fallbackId, col, row, symbolRect, gameManager, customYOffset);
            }
        }
    }

    private void DisableColumns(ColumnOverlays[] cols)
    {
        if (cols == null) return;
        foreach (var col in cols)
        {
            if (col?.rows != null)
            {
                foreach (var go in col.rows)
                {
                    if (go)
                    {
                        ResetWinBoxPosition(go);
                        go.SetActive(false);
                    }
                }
            }
        }
    }

    private void HideWinHolder()
    {
        DisableColumns(winAnimationColumns);
        if (winAnimationParent) winAnimationParent.SetActive(false);
    }

    private GameObject GetWinBoxObject(int col, int row)
    {
        if (winAnimationColumns == null || col < 0 || col >= winAnimationColumns.Length) return null;
        var overlay = winAnimationColumns[col];
        if (overlay == null || overlay.rows == null || row < 0 || row >= overlay.rows.Length) return null;

        GameObject animGO = overlay.rows[row];
        if (animGO == null) return null;

        if (winAnimationParent && !winAnimationParent.activeSelf)
            winAnimationParent.SetActive(true);

        return animGO;
    }

    private GameObject WinBox(ColumnOverlays[] cols, int col, int row)
    {
        if (cols == winAnimationColumns)
        {
            return GetWinBoxObject(col, row);
        }
        return (col >= 0 && col < cols?.Length && cols[col]?.rows != null && row >= 0 && row < cols[col].rows.Length)
            ? cols[col].rows[row] : null;
    }

    private void BuildSymbolSpriteArray()
    {
        symbolSprites = new Sprite[11];
        symbolSprites[0] = spriteBonus;
        symbolSprites[1] = spriteDouble;
        symbolSprites[2] = spriteRed7;
        symbolSprites[3] = spriteBell;
        symbolSprites[4] = spriteB3R;
        symbolSprites[5] = spriteB2R;
        symbolSprites[6] = spriteB1R;
        symbolSprites[7] = spriteWatermelon;
        symbolSprites[8] = spriteOrange;
        symbolSprites[9] = spritePlum;
        symbolSprites[10] = spriteCherry;

        animationSpriteArrays = new List<Sprite>[11];
        animationSpriteArrays[0] = animSpritesBonus;
        animationSpriteArrays[1] = animSpritesDouble;
        animationSpriteArrays[2] = animSpritesRed7;
        animationSpriteArrays[3] = animSpritesBell;
        animationSpriteArrays[4] = animSpritesB3R;
        animationSpriteArrays[5] = animSpritesB2R;
        animationSpriteArrays[6] = animSpritesB1R;
        animationSpriteArrays[7] = animSpritesWatermelon;
        animationSpriteArrays[8] = animSpritesOrange;
        animationSpriteArrays[9] = animSpritesPlum;
        animationSpriteArrays[10] = animSpritesCherry;
    }

    private void InitializeReels()
    {
        middlePosition = 0f;



        int reelCount = (gameManager != null && gameManager.gameConfig != null) ? gameManager.gameConfig.reelCount : (reelTransforms != null ? reelTransforms.Length : 5);
        int rowCount = (gameManager != null && gameManager.gameConfig != null) ? gameManager.gameConfig.rowCount : 3;

        currentDisplayMatrix = new List<List<int>>();
        reelCycleCount = new List<int>();
        for (int col = 0; col < reelCount; col++)
        {
            var defaultCol = new List<int>();
            for (int r = 0; r < rowCount; r++)
            {
                defaultCol.Add(0);
            }
            currentDisplayMatrix.Add(defaultCol);
            reelCycleCount.Add(0);
        }
    }

    internal void SetInitialMatrix(List<List<int>> matrix)
    {
        if (matrix == null || matrix.Count == 0) return;

        int reelCount = matrix.Count;
        int rowCount = (gameManager != null && gameManager.gameConfig != null) ? gameManager.gameConfig.rowCount : 3;

        for (int col = 0; col < reelCount; col++)
        {
            if (matrix[col] != null && matrix[col].Count != rowCount) return;
        }

        currentDisplayMatrix = matrix;

        for (int col = 0; col < reelCount; col++)
        {
            if (col < reelCurveIntensity.Length)
            {
                reelCurveIntensity[col] = 1f;
            }

            if (col < reelImagesList.Count)
            {
                SetReelSymbols(col, matrix[col], true);
            }
        }

        UpdateCylindricalSpinEffect();
    }

    #endregion

    #region Symbol Display

    private float GetTargetYForResult(List<int> columnSymbols)
    {
        return middlePosition + case1StopY;
    }

    private void SetReelSymbols(int columnIndex, List<int> visibleSymbolIds, bool isInitial = false)
    {
        if (columnIndex >= reelImagesList.Count) return;

        var reel = reelImagesList[columnIndex];
        if (reel.images == null || reel.images.Count < 14) return;

        List<int> fillerIds = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 7, 8, 9, 10 };
        for (int i = fillerIds.Count - 1; i > 0; i--)
        {
            int r = Random.Range(0, i + 1);
            int tmp = fillerIds[i];
            fillerIds[i] = fillerIds[r];
            fillerIds[r] = tmp;
        }

        HashSet<int> reservedIndices = new HashSet<int> { 6, 7, 8 };
        if (visibleSymbolIds != null && visibleSymbolIds.Count >= 3)
        {
            SetImageSymbol(reel.images[6], visibleSymbolIds[0]);
            SetImageSymbol(reel.images[7], visibleSymbolIds[1]);
            SetImageSymbol(reel.images[8], visibleSymbolIds[2]);
        }

        int bufferIndex = 0;
        for (int i = 0; i < reel.images.Count; i++)
        {
            if (reservedIndices.Contains(i)) continue;
            SetImageSymbol(reel.images[i], fillerIds[bufferIndex % fillerIds.Count]);
            bufferIndex++;
        }

        if (isInitial && reelTransforms[columnIndex] != null)
        {
            reelTransforms[columnIndex].localPosition = new Vector3(
                reelTransforms[columnIndex].localPosition.x,
                middlePosition + case1StopY,
                0f
            );
        }
    }

    private Sprite GetSymbolSprite(int symbolId)
    {
        if (symbolId < 0 || symbolId >= symbolSprites.Length || symbolSprites[symbolId] == null)
        {
            Debug.LogWarning($"[SlotView] No sprite for symbol id {symbolId}");
            return null;
        }

        return symbolSprites[symbolId];
    }

    #endregion

    #region Spin Animation

    internal void StartSpin()
    {
        if (isSpinning) return;

        if (symbolInfoCard != null) symbolInfoCard.HideCard();

        isSpinning = true;
        if (!featureLogo) ShowLogoNormalText();
        KillAllTweens();

        for (int i = 0; i < reelCurveIntensity.Length; i++)
        {
            if (reelSettleCurveTweens[i] != null)
            {
                reelSettleCurveTweens[i].Kill();
                reelSettleCurveTweens[i] = null;
            }
        }

        DisableAllOverlays();
        AudioManager.Instance?.PlayReelSpinLoop();

        StartCylindricalEffectCoroutine();

        for (int i = 0; i < reelCycleCount.Count; i++)
        {
            reelCycleCount[i] = 0;
        }

        int reelCount = currentDisplayMatrix != null ? currentDisplayMatrix.Count : (gameManager?.gameConfig != null ? gameManager.gameConfig.reelCount : 3);
        int maxCols = Mathf.Min(reelCount, reelTransforms != null ? reelTransforms.Length : 3);

        for (int col = 0; col < maxCols; col++)
        {
            StartReelCycleWithDelay(col, col * reelStartStagger);
        }
    }

    private void StartReelCycleWithDelay(int columnIndex, float delay)
    {
        if (columnIndex >= reelTransforms.Length) return;

        if (delay > 0)
        {
            Sequence startSequence = DOTween.Sequence();
            startSequence.AppendInterval(delay);
            startSequence.OnComplete(() =>
            {
                if (isSpinning)
                {
                    StartReelCycle(columnIndex);
                }
            });
            startSequence.Play();

            if (spinTweens.Count <= columnIndex)
                spinTweens.Add(startSequence);
            else
                spinTweens[columnIndex] = startSequence;
        }
        else
        {
            StartReelCycle(columnIndex);
        }
    }

    private void StartReelCycle(int columnIndex)
    {
        if (columnIndex >= reelTransforms.Length) return;
        if (!isSpinning) return;

        if (columnIndex < reelCurveIntensity.Length)
        {
            if (reelSettleCurveTweens[columnIndex] != null)
            {
                reelSettleCurveTweens[columnIndex].Kill();
                reelSettleCurveTweens[columnIndex] = null;
            }
            reelCurveIntensity[columnIndex] = 1f;
        }

        Transform slotTransform = reelTransforms[columnIndex];
        var reel = (columnIndex < reelImagesList.Count) ? reelImagesList[columnIndex] : null;
        int totalImages = (reel != null && reel.images != null && reel.images.Count > 0) ? reel.images.Count : 14;

        int bufferCount = Mathf.Min(spinBufferCount, totalImages - 3);
        float fullDistance = bufferCount * symbolHeight;
        float halfDistance = fullDistance / 2f;

        float spinTopY = middlePosition + halfDistance;
        float spinBottomY = middlePosition - halfDistance;

        slotTransform.localPosition = new Vector3(slotTransform.localPosition.x, spinTopY, 0);

        float currentSpeed = spinSpeed;
        float loopDuration = fullDistance / currentSpeed;

        Tweener loopTweener = slotTransform.DOLocalMoveY(spinBottomY, loopDuration)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart)
            .OnStepComplete(() =>
            {
                if (columnIndex < reelCycleCount.Count)
                {
                    reelCycleCount[columnIndex]++;
                }
            });

        if (spinTweens.Count <= columnIndex)
            spinTweens.Add(loopTweener);
        else
            spinTweens[columnIndex] = loopTweener;
    }

    #endregion

    #region Stop Spin

    internal void StopSpin(List<List<int>> resultMatrix, System.Action onComplete, bool isTurbo = false)
    {
        int reelCount = resultMatrix != null ? resultMatrix.Count : (gameManager?.gameConfig != null ? gameManager.gameConfig.reelCount : 3);
        int maxCols = Mathf.Min(reelCount, reelTransforms != null ? reelTransforms.Length : 3);

        if (!isSpinning)
        {
            currentDisplayMatrix = resultMatrix;
            for (int col = 0; col < maxCols; col++)
            {
                SetReelSymbols(col, resultMatrix[col], false);
            }
            onComplete?.Invoke();
            return;
        }

        StartCoroutine(StopSpinSequence(resultMatrix, onComplete, false, isTurbo));
    }

    private IEnumerator StopSpinSequence(List<List<int>> resultMatrix, System.Action onComplete, bool isQuickStop, bool isTurbo = false)
    {
        currentDisplayMatrix = resultMatrix;
        int reelCount = resultMatrix != null ? resultMatrix.Count : 3;
        int maxCols = Mathf.Min(reelCount, reelTransforms != null ? reelTransforms.Length : 3);

        if (!isQuickStop && !isTurbo)
        {
            while (true)
            {
                bool allReelsReady = true;
                for (int col = 0; col < maxCols; col++)
                {
                    if (col < reelCycleCount.Count && reelCycleCount[col] < minSpinCyclesBeforeStop)
                    {
                        allReelsReady = false;
                        break;
                    }
                }

                if (allReelsReady) break;
                yield return null;
            }
        }

        float stagger = isQuickStop ? quickStopStagger : (isTurbo ? (reelStopStagger * 0.5f) : reelStopStagger);

        for (int col = 0; col < maxCols; col++)
        {
            float delay = col * stagger;
            StartCoroutine(StopSingleReel(col, resultMatrix[col], delay, isQuickStop || isTurbo));
        }

        float longestStopTime;
        if (isQuickStop)
        {
            longestStopTime = ((maxCols - 1) * stagger) + quickStopDuration;
        }
        else if (isTurbo)
        {
            longestStopTime = ((maxCols - 1) * stagger) + (stopOvershootDuration * 0.5f) + (stopSettleDuration * 0.5f);
        }
        else
        {
            longestStopTime = ((maxCols - 1) * stagger) + stopOvershootDuration + stopSettleDuration;
        }

        yield return new WaitForSeconds(longestStopTime);

        AudioManager.Instance?.StopReelSpinLoop();

        isSpinning = false;

        foreach (var tween in spinTweens)
        {
            tween?.Kill();
        }
        spinTweens.Clear();

        if (reelSettleCurveTweens != null)
        {
            for (int i = 0; i < reelSettleCurveTweens.Length; i++)
            {
                if (reelSettleCurveTweens[i] != null)
                {
                    reelSettleCurveTweens[i].Kill();
                    reelSettleCurveTweens[i] = null;
                }
            }
        }

        if (cylindricalEffectCoroutine != null)
        {
            StopCoroutine(cylindricalEffectCoroutine);
            cylindricalEffectCoroutine = null;
        }

        UpdateCylindricalSpinEffect(force: true);

        onComplete?.Invoke();
    }

    private IEnumerator StopSingleReel(int columnIndex, List<int> targetSymbols, float delay, bool isQuickStop)
    {
        if (delay > 0)
        {
            yield return new WaitForSeconds(delay);
        }

        if (columnIndex < spinTweens.Count && spinTweens[columnIndex] != null)
        {
            spinTweens[columnIndex].Kill();
        }

        Transform slotTransform = reelTransforms[columnIndex];
        slotTransform.DOKill();

        float targetY = GetTargetYForResult(targetSymbols);

        SetReelSymbols(columnIndex, targetSymbols, false);

        if (gameManager?.gameConfig != null && targetSymbols.Contains(gameManager.gameConfig.scatterSymbolId))
            AudioManager.Instance?.PlayDuckLand();

        if (columnIndex < reelCurveIntensity.Length)
        {
            if (reelSettleCurveTweens[columnIndex] != null) reelSettleCurveTweens[columnIndex].Kill();
            reelCurveIntensity[columnIndex] = 1f;
        }

        float landingStartTopY = targetY + (2f * symbolHeight);
        slotTransform.localPosition = new Vector3(
            slotTransform.localPosition.x,
            landingStartTopY,
            0
        );

        AudioManager.Instance?.PlayReelStop();

        if (currentDisplayMatrix != null && columnIndex < currentDisplayMatrix.Count)
        {
            bool hasWild = false;
            int wildId = gameManager?.gameConfig != null ? gameManager.gameConfig.wildSymbolId : 1;
            foreach (int sym in currentDisplayMatrix[columnIndex])
            {
                if (sym == wildId) hasWild = true;
            }
            if (hasWild) AudioManager.Instance?.PlayReelStop();
        }

        if (isQuickStop)
        {
            Sequence quickStopSequence = DOTween.Sequence();

            quickStopSequence.Append(
                slotTransform.DOLocalMoveY(targetY - quickStopOvershoot, quickStopDuration * 0.3f)
                    .SetEase(Ease.OutQuad)
            );

            quickStopSequence.Append(
                slotTransform.DOLocalMoveY(targetY, quickStopDuration * 0.7f)
                    .SetEase(Ease.InOutQuad)
            );

            if (spinTweens.Count <= columnIndex)
                spinTweens.Add(quickStopSequence);
            else
                spinTweens[columnIndex] = quickStopSequence;
        }
        else
        {
            Sequence stopSequence = DOTween.Sequence();

            stopSequence.Append(
                slotTransform.DOLocalMoveY(targetY - stopOvershootDistance, stopOvershootDuration)
                    .SetEase(Ease.OutQuad)
            );

            stopSequence.Append(
                slotTransform.DOLocalMoveY(targetY, stopSettleDuration)
                    .SetEase(Ease.InOutQuad)
            );

            if (spinTweens.Count <= columnIndex)
                spinTweens.Add(stopSequence);
            else
                spinTweens[columnIndex] = stopSequence;
        }
    }

    #endregion

    #region Quick Spin

    internal void QuickStop(List<List<int>> resultMatrix, System.Action onComplete = null)
    {
        if (!isSpinning)
        {
            currentDisplayMatrix = resultMatrix;
            int reelCount = resultMatrix != null ? resultMatrix.Count : 3;
            int maxCols = Mathf.Min(reelCount, reelTransforms != null ? reelTransforms.Length : 3);

            for (int col = 0; col < maxCols; col++)
            {
                if (col < reelTransforms.Length)
                {
                    SetReelSymbols(col, resultMatrix[col], false);
                    reelTransforms[col].localPosition = new Vector3(
                        reelTransforms[col].localPosition.x,
                        middlePosition + case1StopY,
                        0
                    );
                }
            }

            onComplete?.Invoke();
            return;
        }

        StartCoroutine(StopSpinSequence(resultMatrix, onComplete, true));
    }

    internal void CancelSpin()
    {
        isSpinning = false;
        KillAllTweens();
        DisableAllOverlays();
        for (int col = 0; col < reelTransforms.Length; col++)
        {
            if (reelTransforms[col] == null) continue;
            reelTransforms[col].localPosition = new Vector3(
                reelTransforms[col].localPosition.x, middlePosition + case1StopY, 0f);
        }
        UpdateCylindricalSpinEffect(force: true);
    }

    #endregion


    #region Win Line Animation

    internal void ShowWinLineAnimation(List<WinLine> winLines, System.Action onComplete, bool playWinSound = true)
    {
        if (winLines == null || winLines.Count == 0)
        {
            onComplete?.Invoke();
            return;
        }

        KillWinTweens();
        winAnimationCoroutine = StartCoroutine(PlaySingleWinLineAnimation(winLines, onComplete, playWinSound));
    }

    private IEnumerator PlaySingleWinLineAnimation(List<WinLine> winLines, System.Action onComplete, bool playWinSound = true)
    {
        if (winLines == null || winLines.Count == 0)
        {
            onComplete?.Invoke();
            yield break;
        }

        HashSet<int> flatPositions = new HashSet<int>();
        double totalWinAmount = 0;
        foreach (var line in winLines)
        {
            if (line != null)
            {
                totalWinAmount += line.winAmount;
                if (line.positions != null)
                {
                    foreach (int pos in line.positions)
                    {
                        flatPositions.Add(pos);
                    }
                }
            }
        }

        if (flatPositions.Count == 0)
        {
            onComplete?.Invoke();
            yield break;
        }

        bool inFreeGames = gameManager != null && gameManager.isInFreeSpins;
        PickWinBorder();
        if (!inFreeGames) ShowLogoWinText(totalWinAmount);
        if (!inFreeGames && showTotalWinAtPhase1) ShowPhase1TotalWin(totalWinAmount);

        if (playWinSound)
        {
            if (HasFramedSymbolInWin(flatPositions)) AudioManager.Instance?.PlayFramedSymbolWin();
            else AudioManager.Instance?.PlayWinLinePhase1Start();
        }

        bool isAutoPlaying = (gameManager != null && (gameManager.isAutoPlaying || inFreeGames) && !gameManager.IsSpecialWinPending);

        if (isAutoPlaying)
        {
            yield return StartCoroutine(AnimateWinPositionsSingleLoop(flatPositions));
            HideWinHolder();
            HidePhase1TotalWinText(true);
            yield return new WaitForSeconds(0.15f);
            onComplete?.Invoke();
        }
        else
        {
            StartContinuousWinAnimation(flatPositions);
            onComplete?.Invoke();
            if (useLineWinPresentation && WinBordersActive())
                yield return RunWinLineCycleBordered(winLines, flatPositions, totalWinAmount);
            else
                yield return RunWinLineCycle(winLines, flatPositions, totalWinAmount);
        }
    }

    private bool HasFramedSymbolInWin(HashSet<int> flatPositions)
    {
        if (flatPositions == null || framedSymbolIds == null || currentDisplayMatrix == null) return false;
        int reelCount = (gameManager != null && gameManager.gameConfig != null) ? gameManager.gameConfig.reelCount : 5;
        if (reelCount <= 0) return false;

        foreach (int flatIndex in flatPositions)
        {
            int row = flatIndex / reelCount;
            int col = flatIndex % reelCount;
            if (col < 0 || col >= currentDisplayMatrix.Count || currentDisplayMatrix[col] == null) continue;
            if (row < 0 || row >= currentDisplayMatrix[col].Count) continue;

            int symbolId = currentDisplayMatrix[col][row];
            for (int i = 0; i < framedSymbolIds.Length; i++)
            {
                if (framedSymbolIds[i] == symbolId) return true;
            }
        }
        return false;
    }

    private IEnumerator RunWinLineCycle(List<WinLine> winLines, HashSet<int> allPositions, double totalWinAmount)
    {
        yield return new WaitForSeconds(phase1Duration);

        List<WinLine> cycleLines = new List<WinLine>();
        foreach (var line in winLines)
        {
            if (line != null && line.positions != null && line.positions.Count > 0)
                cycleLines.Add(line);
        }
        if (cycleLines.Count == 0) yield break;

        for (int cycle = 0; cycle < lineCycleCount; cycle++)
        {
            foreach (var line in cycleLines)
            {
                KillWinTweens(false);
                StartContinuousWinAnimation(line.positions);
                ShowWinLineCycleVisuals(line);
                yield return new WaitForSeconds(lineCycleDuration);
            }
        }

        KillWinTweens(false);
        StartContinuousWinAnimation(allPositions);
        ShowPhase1TotalWin(totalWinAmount);
    }

    #region Per-Line Win Presentation

    private IEnumerator RunWinLineCycleBordered(List<WinLine> winLines, HashSet<int> allPositions, double totalWinAmount)
    {
        yield return new WaitForSeconds(phase1Duration);

        // lineId < 0 (scatter) is not part of this cycle; its cells stay in the all-wins view only
        List<WinLine> cycleLines = new List<WinLine>();
        foreach (var line in winLines)
        {
            if (line != null && line.lineId >= 0 && line.positions != null && line.positions.Count > 0)
                cycleLines.Add(line);
        }
        if (cycleLines.Count == 0) yield break;

        // the border chosen at the start of the win is used again for the all-wins view at the end
        int allWinsBorderIndex = currentWinBorderIndex;

        // each line gets its own random border, the same one in every cycle
        int[] lineBorders = new int[cycleLines.Count];
        for (int i = 0; i < lineBorders.Length; i++)
        {
            lineBorders[i] = Random.Range(0, winBorderSprites.Length);
        }

        for (int cycle = 0; cycle < lineCycleCount; cycle++)
        {
            for (int i = 0; i < cycleLines.Count; i++)
            {
                WinLine line = cycleLines[i];
                KillWinTweens(false);
                currentWinBorderIndex = lineBorders[i];
                StartContinuousWinAnimation(line.positions);
                ShowLineWinText(line);
                yield return new WaitForSeconds(lineCycleDuration);
            }
        }

        KillWinTweens(false);
        currentWinBorderIndex = allWinsBorderIndex;
        StartContinuousWinAnimation(allPositions);
        if (showTotalWinAtPhase1) ShowPhase1TotalWin(totalWinAmount);
    }

    private void ShowLineWinText(WinLine line)
    {
        if (line == null || line.positions == null || line.positions.Count == 0) return;

        int reelCount = (gameManager != null && gameManager.gameConfig != null) ? gameManager.gameConfig.reelCount : 5;
        if (reelCount <= 0) return;

        // leftmost winning cell of the line decides the row: row 0 = UP, row 1 = MID, row 2 = DOWN
        int bestCol = int.MaxValue;
        int bestRow = 1;
        foreach (int flatIndex in line.positions)
        {
            int row = flatIndex / reelCount;
            int col = flatIndex % reelCount;
            if (col < bestCol)
            {
                bestCol = col;
                bestRow = row;
            }
        }
        if (bestCol == int.MaxValue) return;

        TMPro.TMP_Text text = phase1TotalWinText;
        if (bestRow == 0 && winLineTextUp != null) text = winLineTextUp;
        else if (bestRow == 2 && winLineTextDown != null) text = winLineTextDown;
        if (text == null) return;

        text.text = FormatWinSpriteText(line.winAmount);
        if (snapLineTextToCell) SnapTextToWinCell(text.transform, bestCol, bestRow);
        AnimateLineWinText(text.transform);
    }

    private void SnapTextToWinCell(Transform tr, int col, int row)
    {
        if (tr == null) return;

        GameObject cell = WinBox(winAnimationColumns, col, row);
        if (cell == null) return;

        // use the border (it hugs the symbol); fall back to the win cell itself
        RectTransform target = null;
        Image border = FindWinBorderImage(cell);
        if (border != null) target = border.rectTransform;
        if (target == null) target = cell.transform as RectTransform;
        if (target == null) return;

        Vector3 worldCenter = target.TransformPoint(target.rect.center);
        tr.position = new Vector3(worldCenter.x, worldCenter.y, tr.position.z);
    }

    private void AnimateLineWinText(Transform tr)
    {
        if (tr == null) return;

        tr.DOKill();
        tr.localRotation = Quaternion.identity;
        tr.localScale = Vector3.zero;
        tr.gameObject.SetActive(true);

        float grow = Mathf.Max(0.01f, lineTextGrowDuration);
        float pulse = Mathf.Max(0.02f, lineTextPulseDuration);
        float spiral = Mathf.Max(0.01f, lineTextSpiralDuration);

        Sequence seq = DOTween.Sequence();
        seq.Append(tr.DOScale(1f, grow).SetEase(Ease.OutBack));
        int pulses = Mathf.Max(1, lineTextPulseCount);
        for (int p = 0; p < pulses; p++)
        {
            seq.Append(tr.DOScale(lineTextPulseScale, pulse * 0.5f).SetEase(Ease.InOutSine));
            seq.Append(tr.DOScale(1f, pulse * 0.5f).SetEase(Ease.InOutSine));
        }
        // (the second half of each pulse is inside the pulse loop above)
        seq.Append(tr.DOScale(0f, spiral).SetEase(Ease.InBack));
        seq.Join(tr.DOLocalRotate(new Vector3(0f, 0f, 360f * lineTextSpiralTurns), spiral, RotateMode.FastBeyond360).SetEase(Ease.InQuad));
        winTweens.Add(seq);
    }

    #endregion

    private void ShowWinLineCycleVisuals(WinLine line)
    {
        int lineIndex = line.lineId;

        if (paylineObjects != null && lineIndex >= 0 && lineIndex < paylineObjects.Length && paylineObjects[lineIndex] != null)
            paylineObjects[lineIndex].SetActive(true);

        TMPro.TMP_Text text = phase1TotalWinText;
        var paylines = (gameManager != null && gameManager.gameConfig != null) ? gameManager.gameConfig.paylines : null;
        if (lineIndex >= 0 && paylines != null && lineIndex < paylines.Count && paylines[lineIndex] != null && paylines[lineIndex].Count > 2)
        {
            int row = paylines[lineIndex][2];
            if (row == 0 && winLineTextUp != null) text = winLineTextUp;
            else if (row == 2 && winLineTextDown != null) text = winLineTextDown;
        }

        if (text != null)
        {
            text.text = FormatWinSpriteText(line.winAmount);
            AnimateTextScaleAppear(text.transform);
        }
    }

    private void HideWinLineCycleVisuals()
    {
        if (paylineObjects != null)
        {
            foreach (var go in paylineObjects)
            {
                if (go != null) go.SetActive(false);
            }
        }
        HideCycleText(winLineTextUp);
        HideCycleText(winLineTextDown);
    }

    private void HideCycleText(TMPro.TMP_Text t)
    {
        if (t == null) return;
        t.transform.DOKill();
        t.transform.localScale = Vector3.one;
        t.gameObject.SetActive(false);
    }

    private void ApplyWinBoxScale(GameObject animGO, Image symbolImage)
    {
        if (animGO == null || symbolImage == null) return;
        if (!winBoxBaseScales.ContainsKey(animGO)) winBoxBaseScales[animGO] = animGO.transform.localScale;
        float s = symbolImage.rectTransform.localScale.x;
        animGO.transform.localScale = winBoxBaseScales[animGO] * s;
    }

    private void ApplyWinAnimSymbolScale(GameObject animGO, ImageAnimation imageAnim, int symbolId)
    {
        if (animGO == null || imageAnim == null) return;
        // Only scale the animated image when it is a child of the win cell (so the border next to it keeps its size)
        if (imageAnim.transform == animGO.transform) return;
        float s = 1f;
        if (winAnimSymbolScale != null && symbolId >= 0 && symbolId < winAnimSymbolScale.Length && winAnimSymbolScale[symbolId] > 0f)
            s = winAnimSymbolScale[symbolId];
        imageAnim.transform.localScale = new Vector3(s, s, 1f);
    }

    private void PlayStaticWinPulse(GameObject animGO, ImageAnimation imageAnim, Image symbolImage, bool loop)
    {
        Image boxImage = imageAnim.rendererDelegate != null ? imageAnim.rendererDelegate : imageAnim.GetComponent<Image>();
        if (boxImage == null) boxImage = animGO.GetComponentInChildren<Image>();
        if (boxImage == null) return;

        Transform t = animGO.transform;
        if (!winBoxBaseScales.ContainsKey(animGO)) winBoxBaseScales[animGO] = t.localScale;
        Vector3 baseScale = winBoxBaseScales[animGO];
        Vector3 restScale = baseScale * staticSymbolBoxScale;
        t.localScale = restScale;

        imageAnim.StopAnimation();
        animGO.SetActive(true);
        boxImage.DOKill();
        boxImage.sprite = symbolImage.sprite;
        Color bc = boxImage.color;
        boxImage.color = new Color(bc.r, bc.g, bc.b, 1f);
        boxImage.enabled = true;
        boxImage.gameObject.SetActive(true);

        symbolImage.DOKill();
        Color sc = symbolImage.color;
        symbolImage.color = new Color(sc.r, sc.g, sc.b, 0f);
        symbolImage.enabled = false;
        symbolImage.gameObject.SetActive(false);

        Tween pulse = t.DOScale(restScale * staticPulseAmount, staticPulseLegDuration)
    .SetLoops(loop ? -1 : 2, LoopType.Yoyo)
    .SetEase(Ease.InOutSine);

        if (!loop)
        {
            pulse.OnComplete(() =>
            {
                ResetWinBoxPosition(animGO);
                animGO.SetActive(false);
                symbolImage.gameObject.SetActive(true);
                symbolImage.enabled = true;
                Color c2 = symbolImage.color;
                symbolImage.color = new Color(c2.r, c2.g, c2.b, 1f);
            });
        }
        winTweens.Add(pulse);
    }

    private IEnumerator AnimateWinPositionsSingleLoop(IEnumerable<int> flatPositions)
    {
        if (WinBordersActive())
            return AnimateWinBordersSingleLoop(flatPositions);
        return AnimateWinPositionsSingleLoopLegacy(flatPositions);
    }

    private IEnumerator AnimateWinPositionsSingleLoopLegacy(IEnumerable<int> flatPositions)
    {
        if (flatPositions == null) yield break;

        int reelCount = (gameManager != null && gameManager.gameConfig != null) ? gameManager.gameConfig.reelCount : 3;
        int rowLimit = (gameManager != null && gameManager.gameConfig != null) ? gameManager.gameConfig.rowCount : 3;

        List<ImageAnimation> activeAnims = new List<ImageAnimation>();
        int completedCount = 0;
        bool isCompleted = false;

        foreach (int flatIndex in flatPositions)
        {
            int row = flatIndex / reelCount;
            int col = flatIndex % reelCount;

            if (col < 0 || col >= 5 || row < 0 || row >= rowLimit) continue;

            if (col >= reelImagesList.Count) continue;
            var reel = reelImagesList[col];
            if (reel.images == null || reel.images.Count < 3) continue;

            int imageIndex = 6 + row;
            if (imageIndex >= reel.images.Count) continue;

            Image symbolImage = reel.images[imageIndex];
            if (symbolImage == null) continue;

            var animGO = WinBox(winAnimationColumns, col, row);
            if (animGO == null) continue;

            ImageAnimation imageAnim = animGO.GetComponentInChildren<ImageAnimation>(true);
            if (imageAnim == null) continue;

            if (currentDisplayMatrix == null || col >= currentDisplayMatrix.Count || row >= currentDisplayMatrix[col].Count) continue;
            int symbolId = currentDisplayMatrix[col][row];
            if (symbolId < 0 || symbolId >= animationSpriteArrays.Length) continue;

            List<Sprite> animSprites = animationSpriteArrays[symbolId];
            if (animSprites == null || animSprites.Count == 0)
            {
                PlayStaticWinPulse(animGO, imageAnim, symbolImage, false);
                continue;
            }

            imageAnim.textureArray = animSprites;
            imageAnim.animationMode = ImageAnimation.AnimationMode.SINGLE_PHASE;
            imageAnim.useDynamicFramerate = true;
            imageAnim.dynamicLoopDuration = winSymbolLoopDuration;
            imageAnim.doLoopAnimation = true;
            imageAnim.delayBetweenLoop = 0f;

            animGO.SetActive(true);
            ApplyWinBoxScale(animGO, symbolImage);
            ApplyWinAnimSymbolScale(animGO, imageAnim, symbolId);
            Image animRenderer = imageAnim.rendererDelegate != null ? imageAnim.rendererDelegate : imageAnim.GetComponent<Image>();
            if (animRenderer == null && animGO != null) animRenderer = animGO.GetComponentInChildren<Image>();
            if (animRenderer != null)
            {
                animRenderer.DOKill();
                Color c = animRenderer.color;
                animRenderer.color = new Color(c.r, c.g, c.b, 1f);
                animRenderer.enabled = true;
                animRenderer.gameObject.SetActive(true);
            }

            if (symbolImage != null)
            {
                symbolImage.DOKill();
                Color c = symbolImage.color;
                symbolImage.color = new Color(c.r, c.g, c.b, 0f);
                symbolImage.enabled = false;
                symbolImage.gameObject.SetActive(false);
            }

            activeAnims.Add(imageAnim);

            imageAnim.onLoopComplete = (currentLoop) =>
            {
                if (currentLoop >= 1)
                {
                    imageAnim.onLoopComplete = null;
                    imageAnim.StopAnimation();
                    if (animGO != null)
                    {
                        ResetWinBoxPosition(animGO);
                        animGO.SetActive(false);
                    }

                    if (symbolImage != null)
                    {
                        symbolImage.DOKill();
                        Color c = symbolImage.color;
                        symbolImage.color = new Color(c.r, c.g, c.b, 1f);
                        symbolImage.enabled = true;
                        symbolImage.gameObject.SetActive(true);
                    }

                    completedCount++;
                    if (completedCount >= activeAnims.Count)
                    {
                        isCompleted = true;
                    }
                }
            };
        }

        foreach (var imageAnim in activeAnims)
        {
            imageAnim.StartAnimation();
        }

        if (activeAnims.Count > 0)
        {
            yield return new WaitUntil(() => isCompleted);
        }
        else
        {
            yield return new WaitForSeconds(winSymbolLoopDuration);
        }
    }

    private void StartContinuousWinAnimation(IEnumerable<int> flatPositions)
    {
        if (WinBordersActive())
        {
            StartContinuousWinBorders(flatPositions);
            return;
        }
        StartContinuousWinAnimationLegacy(flatPositions);
    }

    private void StartContinuousWinAnimationLegacy(IEnumerable<int> flatPositions)
    {
        if (flatPositions == null) return;

        int reelCount = (gameManager != null && gameManager.gameConfig != null) ? gameManager.gameConfig.reelCount : 3;
        int rowLimit = (gameManager != null && gameManager.gameConfig != null) ? gameManager.gameConfig.rowCount : 3;

        if (winAnimationParent && !winAnimationParent.activeSelf)
        {
            winAnimationParent.SetActive(true);
        }

        foreach (int flatIndex in flatPositions)
        {
            int row = flatIndex / reelCount;
            int col = flatIndex % reelCount;

            if (col < 0 || col >= 5 || row < 0 || row >= rowLimit) continue;

            if (col >= reelImagesList.Count) continue;
            var reel = reelImagesList[col];
            if (reel.images == null || reel.images.Count < 3) continue;

            int imageIndex = 6 + row;
            if (imageIndex >= reel.images.Count) continue;

            Image symbolImage = reel.images[imageIndex];
            if (symbolImage == null) continue;

            var animGO = WinBox(winAnimationColumns, col, row);
            if (animGO == null) continue;

            ImageAnimation imageAnim = animGO.GetComponentInChildren<ImageAnimation>(true);
            if (imageAnim == null) continue;

            if (currentDisplayMatrix == null || col >= currentDisplayMatrix.Count || row >= currentDisplayMatrix[col].Count) continue;
            int symbolId = currentDisplayMatrix[col][row];
            if (symbolId < 0 || symbolId >= animationSpriteArrays.Length) continue;

            List<Sprite> animSprites = animationSpriteArrays[symbolId];
            if (animSprites == null || animSprites.Count == 0)
            {
                PlayStaticWinPulse(animGO, imageAnim, symbolImage, true);
                continue;
            }

            imageAnim.textureArray = animSprites;
            imageAnim.animationMode = ImageAnimation.AnimationMode.SINGLE_PHASE;
            imageAnim.useDynamicFramerate = true;
            imageAnim.dynamicLoopDuration = winSymbolLoopDuration;
            imageAnim.doLoopAnimation = true;
            imageAnim.delayBetweenLoop = 0f;
            imageAnim.onLoopComplete = null;

            animGO.SetActive(true);
            ApplyWinBoxScale(animGO, symbolImage);
            ApplyWinAnimSymbolScale(animGO, imageAnim, symbolId);
            Image animRenderer = imageAnim.rendererDelegate != null ? imageAnim.rendererDelegate : imageAnim.GetComponent<Image>();
            if (animRenderer == null && animGO != null) animRenderer = animGO.GetComponentInChildren<Image>();
            if (animRenderer != null)
            {
                animRenderer.DOKill();
                Color c = animRenderer.color;
                animRenderer.color = new Color(c.r, c.g, c.b, 1f);
                animRenderer.enabled = true;
                animRenderer.gameObject.SetActive(true);
            }

            if (symbolImage != null)
            {
                symbolImage.DOKill();
                Color c = symbolImage.color;
                symbolImage.color = new Color(c.r, c.g, c.b, 0f);
                symbolImage.enabled = false;
                symbolImage.gameObject.SetActive(false);
            }

            imageAnim.StartAnimation();
        }
    }

    #region Win Borders

    private bool WinBordersActive()
    {
        return useWinBorders && winBorderSprites != null && winBorderSprites.Length > 0;
    }

    private void PickWinBorder()
    {
        if (!WinBordersActive())
        {
            currentWinBorderIndex = -1;
            return;
        }
        currentWinBorderIndex = Random.Range(0, winBorderSprites.Length);
    }

    private Image FindWinBorderImage(GameObject cell)
    {
        if (cell == null) return null;
        Transform t = cell.transform.Find(winBorderChildName);
        if (t == null) return null;
        return t.GetComponent<Image>();
    }

    private bool ShowWinBorder(GameObject cell, bool loop)
    {
        if (cell == null) return false;

        Image border = FindWinBorderImage(cell);
        if (border == null)
        {
            Debug.LogWarning($"[SlotView] No '{winBorderChildName}' Image found under win cell '{cell.name}'");
            return false;
        }

        if (currentWinBorderIndex < 0 || currentWinBorderIndex >= winBorderSprites.Length) PickWinBorder();
        if (currentWinBorderIndex < 0) return false;

        Sprite borderSprite = winBorderSprites[currentWinBorderIndex];
        if (borderSprite == null) return false;

        border.DOKill();
        border.sprite = borderSprite;
        border.raycastTarget = false;
        border.enabled = true;

        cell.SetActive(true);
        border.gameObject.SetActive(true);

        Color c = border.color;
        border.color = new Color(c.r, c.g, c.b, 1f);

        float leg = Mathf.Max(0.05f, winBorderPulseLegDuration);
        Tween pulse = DOTween.To(
                () => border.color.a,
                a => { Color cc = border.color; cc.a = a; border.color = cc; },
                winBorderMinAlpha,
                leg)
            .SetEase(Ease.InOutSine)
            .SetLoops(loop ? -1 : 2, LoopType.Yoyo)
            .SetTarget(border);
        winTweens.Add(pulse);
        return true;
    }

    private int ShowWinBordersForPositions(IEnumerable<int> flatPositions, bool loop)
    {
        if (flatPositions == null) return 0;

        int reelCount = (gameManager != null && gameManager.gameConfig != null) ? gameManager.gameConfig.reelCount : 5;
        int rowLimit = (gameManager != null && gameManager.gameConfig != null) ? gameManager.gameConfig.rowCount : 3;
        if (reelCount <= 0) return 0;

        if (winAnimationParent && !winAnimationParent.activeSelf)
        {
            winAnimationParent.SetActive(true);
        }

        int shown = 0;
        foreach (int flatIndex in flatPositions)
        {
            int row = flatIndex / reelCount;
            int col = flatIndex % reelCount;

            if (col < 0 || col >= 5 || row < 0 || row >= rowLimit) continue;

            GameObject cell = WinBox(winAnimationColumns, col, row);
            if (cell == null) continue;

            if (ShowWinBorder(cell, loop)) shown++;
        }
        return shown;
    }

    private void StartContinuousWinBorders(IEnumerable<int> flatPositions)
    {
        if (flatPositions == null) return;
        if (currentWinBorderIndex < 0) PickWinBorder();
        ShowWinBordersForPositions(flatPositions, true);
    }

    private IEnumerator AnimateWinBordersSingleLoop(IEnumerable<int> flatPositions)
    {
        if (flatPositions == null) yield break;
        if (currentWinBorderIndex < 0) PickWinBorder();
        ShowWinBordersForPositions(flatPositions, false);
        yield return new WaitForSeconds(Mathf.Max(0.05f, winBorderPulseLegDuration) * 2f + 0.05f);
    }

    #endregion

    #region Logo Texts

    private void ShowLogoNormalText()
    {
        if (logoWinText != null) logoWinText.SetActive(false);
        if (logoNormalText != null) logoNormalText.SetActive(true);
    }

    private void ShowLogoWinText(double winAmount)
    {
        if (logoWinAmountText != null)
        {
            logoWinAmountText.text = winAmount.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
        }
        if (logoNormalText != null) logoNormalText.SetActive(false);
        if (logoWinText != null) logoWinText.SetActive(true);
    }

    #endregion

    private void ShowPhase1TotalWin(double totalWinAmount)
    {
        if (phase1TotalWinText != null)
        {
            phase1TotalWinText.text = FormatWinSpriteText(totalWinAmount);
            AnimateTextScaleAppear(phase1TotalWinText.transform);
        }
    }

    // Digit -> sprite index comes from the Inspector (Win Number Sprites). Update it there if the sprite asset changes.
    private string FormatWinSpriteText(double amount)
    {
        string input = amount.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
        var sb = new System.Text.StringBuilder();
        foreach (char c in input)
        {
            int d = c - '0';
            if (c >= '0' && c <= '9' && winDigitSpriteIndex != null && d < winDigitSpriteIndex.Length)
                sb.Append("<sprite=").Append(winDigitSpriteIndex[d]).Append(">");
            else if (c == '.') sb.Append("<sprite=").Append(winDotSpriteIndex).Append(">");
            else if (c == ',') sb.Append("<sprite=").Append(winCommaSpriteIndex).Append(">");
            else sb.Append(c);
        }
        return sb.ToString();
    }

    private void HidePhase1TotalWinText(bool animate = true)
    {
        if (phase1TotalWinText != null)
        {
            if (animate)
            {
                AnimateTextScaleDisappear(phase1TotalWinText.transform);
            }
            else
            {
                phase1TotalWinText.transform.DOKill();
                phase1TotalWinText.transform.localScale = Vector3.one;
                phase1TotalWinText.gameObject.SetActive(false);
            }
        }
    }

    private void AnimateTextScaleAppear(Transform textTransform, float popScale = 1.2f, float durationUp = 0.15f, float durationDown = 0.10f)
    {
        if (textTransform == null) return;
        textTransform.DOKill();
        textTransform.localScale = Vector3.zero;
        textTransform.gameObject.SetActive(true);

        Sequence seq = DOTween.Sequence();
        seq.Append(textTransform.DOScale(popScale, durationUp).SetEase(Ease.OutQuad));
        seq.Append(textTransform.DOScale(1.0f, durationDown).SetEase(Ease.InQuad));
        winTweens.Add(seq);
    }

    private void AnimateTextScaleDisappear(Transform textTransform, float duration = 0.15f, System.Action onComplete = null)
    {
        if (textTransform == null)
        {
            onComplete?.Invoke();
            return;
        }

        textTransform.DOKill();
        if (textTransform.gameObject.activeSelf)
        {
            Sequence seq = DOTween.Sequence();
            seq.Append(textTransform.DOScale(Vector3.zero, duration).SetEase(Ease.InQuad));
            seq.OnComplete(() =>
            {
                textTransform.gameObject.SetActive(false);
                textTransform.localScale = Vector3.one;
                onComplete?.Invoke();
            });
            winTweens.Add(seq);
        }
        else
        {
            textTransform.localScale = Vector3.one;
            textTransform.gameObject.SetActive(false);
            onComplete?.Invoke();
        }
    }


    private void KillWinTweens(bool stopCoroutine = true)
    {
        foreach (var tween in winTweens)
        {
            tween?.Kill();
        }
        winTweens.Clear();

        if (stopCoroutine && winAnimationCoroutine != null)
        {
            StopCoroutine(winAnimationCoroutine);
            winAnimationCoroutine = null;
        }

        if (winAnimationColumns != null)
        {
            foreach (var col in winAnimationColumns)
            {
                if (col?.rows != null)
                {
                    foreach (var animGO in col.rows)
                    {
                        if (animGO != null)
                        {
                            ImageAnimation imageAnim = animGO.GetComponentInChildren<ImageAnimation>(true);
                            if (imageAnim != null)
                            {
                                imageAnim.onLoopComplete = null;
                                Image animRenderer = imageAnim.rendererDelegate != null ? imageAnim.rendererDelegate : imageAnim.GetComponent<Image>();
                                if (animRenderer == null) animRenderer = animGO.GetComponentInChildren<Image>();
                                if (animRenderer != null)
                                {
                                    animRenderer.DOKill();
                                    Color ac = animRenderer.color;
                                    animRenderer.color = new Color(ac.r, ac.g, ac.b, 1f);
                                }
                                imageAnim.StopAnimation();
                            }
                            if (animGO.activeSelf)
                            {
                                animGO.SetActive(false);
                            }
                        }
                    }
                }
            }
        }

        DisableColumns(winAnimationColumns);
        if (winAnimationParent) winAnimationParent.SetActive(false);
        HidePhase1TotalWinText(false);
        HideWinLineCycleVisuals();

        foreach (var reel in reelImagesList)
        {
            if (reel.images != null)
            {
                foreach (var image in reel.images)
                {
                    if (image != null)
                    {
                        image.DOKill();
                        image.transform.localScale = Vector3.one;
                        Color c = image.color;
                        image.color = new Color(c.r, c.g, c.b, 1f);
                        image.enabled = true;
                        if (!image.gameObject.activeSelf)
                        {
                            image.gameObject.SetActive(true);
                        }
                    }
                }
                UpdateCylindricalSpinEffect(force: true);
            }
        }
    }

    #endregion



    internal List<List<int>> GetCurrentDisplayMatrix()
    {
        return currentDisplayMatrix;
    }

    internal bool IsSpinning()
    {
        return isSpinning;
    }


    private void KillAllTweens()
    {
        foreach (var tween in spinTweens)
        {
            tween?.Kill();
        }
        spinTweens.Clear();

        if (reelSettleCurveTweens != null)
        {
            for (int i = 0; i < reelSettleCurveTweens.Length; i++)
            {
                if (reelSettleCurveTweens[i] != null)
                {
                    reelSettleCurveTweens[i].Kill();
                    reelSettleCurveTweens[i] = null;
                }
            }
        }

        if (cylindricalEffectCoroutine != null)
        {
            StopCoroutine(cylindricalEffectCoroutine);
            cylindricalEffectCoroutine = null;
        }

        KillWinTweens();
    }

    #region Cylindrical Spin Effect Coroutine

    private bool IsAnySettleTweenActive()
    {
        if (reelSettleCurveTweens == null) return false;
        for (int i = 0; i < reelSettleCurveTweens.Length; i++)
        {
            if (reelSettleCurveTweens[i] != null && reelSettleCurveTweens[i].IsActive() && reelSettleCurveTweens[i].IsPlaying())
                return true;
        }
        return false;
    }

    private void StartCylindricalEffectCoroutine()
    {
        if (!enableCylindricalEffect) return;
        if (cylindricalEffectCoroutine != null)
        {
            StopCoroutine(cylindricalEffectCoroutine);
            cylindricalEffectCoroutine = null;
        }
        cylindricalEffectCoroutine = StartCoroutine(CylindricalSpinEffectRoutine());
    }

    private IEnumerator CylindricalSpinEffectRoutine()
    {
        while (isSpinning || IsAnySettleTweenActive())
        {
            UpdateCylindricalSpinEffect(force: false);
            yield return null;
        }
        UpdateCylindricalSpinEffect(force: true);
        cylindricalEffectCoroutine = null;
    }

    private void UpdateCylindricalSpinEffect(bool force = false)
    {
        if (!enableCylindricalEffect || reelTransforms == null || reelImagesList == null) return;

        int maxCols = Mathf.Min(reelTransforms.Length, reelImagesList.Count);

        float effectiveVisibleHalfHeight = visibleHalfHeight;
        if (visibleAreaRectTransform != null && visibleAreaRectTransform.rect.height > 0)
        {
            effectiveVisibleHalfHeight = visibleAreaRectTransform.rect.height * 0.5f;
        }
        float effectiveOuterHalfHeight = Mathf.Max(outerHalfHeight, effectiveVisibleHalfHeight * 1.5f);

        float invVisibleHalfHeight = 1f / Mathf.Max(1f, effectiveVisibleHalfHeight);
        float invOuterRange = 1f / Mathf.Max(1f, effectiveOuterHalfHeight - effectiveVisibleHalfHeight);

        for (int col = 0; col < maxCols; col++)
        {
            Transform slotTransform = reelTransforms[col];
            if (slotTransform == null) continue;

            var reel = reelImagesList[col];
            if (reel == null || reel.images == null) continue;

            float intensity = (col < reelCurveIntensity.Length) ? reelCurveIntensity[col] : 1f;

            float centerImageLocalY = (reel.images.Count > 7 && reel.images[7] != null) ? reel.images[7].rectTransform.localPosition.y : -305.5f;
            float slotOffsetFromCase1 = slotTransform.localPosition.y - case1StopY;

            int imgCount = reel.images.Count;
            for (int i = 0; i < imgCount; i++)
            {
                Image img = reel.images[i];
                if (img == null) continue;

                RectTransform rect = img.rectTransform;
                if (rect == null) continue;

                float yRel = (rect.localPosition.y - centerImageLocalY) + slotOffsetFromCase1;
                float absY = Mathf.Abs(yRel);

                float targetX = 0f;
                float targetScale = 1f;

                if (absY <= effectiveVisibleHalfHeight)
                {
                    float t = absY * invVisibleHalfHeight;
                    float curveFactor = t * t * intensity;

                    if (col == 0)
                    {
                        targetX = Mathf.Lerp(0f, leftReelEdgeX, curveFactor);
                    }
                    else if (col == 2)
                    {
                        targetX = Mathf.Lerp(0f, rightReelEdgeX, curveFactor);
                    }

                    targetScale = Mathf.Lerp(1f, edgeScale, curveFactor);
                }
                else
                {
                    float extraT = Mathf.Clamp01((absY - effectiveVisibleHalfHeight) * invOuterRange);

                    if (col == 0)
                    {
                        targetX = Mathf.Lerp(leftReelEdgeX, leftReelOuterX, extraT) * intensity;
                    }
                    else if (col == 2)
                    {
                        targetX = Mathf.Lerp(rightReelEdgeX, rightReelOuterX, extraT) * intensity;
                    }

                    targetScale = Mathf.Lerp(1f, Mathf.Lerp(edgeScale, outerScale, extraT), intensity);
                }

                float boost = Mathf.Lerp(middleRowBoost, 1f, Mathf.Clamp01(absY * invVisibleHalfHeight));
                targetScale *= boost;
                Vector2 anchoredPos = rect.anchoredPosition;
                if (force || !Mathf.Approximately(anchoredPos.x, targetX))
                {
                    rect.anchoredPosition = new Vector2(targetX, anchoredPos.y);
                }

                Vector3 localScale = rect.localScale;
                if (force || !Mathf.Approximately(localScale.x, targetScale))
                {
                    rect.localScale = new Vector3(targetScale, targetScale, targetScale);
                }
            }
        }
    }

    #endregion

    #region Cleanup

    private void OnDestroy()
    {
        KillAllTweens();
    }

    #endregion

    [Header("Duck Feature - Dims (element 0 = leftmost reel)")]
    [SerializeField] private GameObject[] duckDims = new GameObject[5];
    [SerializeField] private float dimFlashStep = 0.1f;
    [SerializeField] private float dimFlashPause = 0.2f;

    [Header("Duck Feature - Pulse")]
    [SerializeField] private float duckPulseScale = 1.15f;
    [SerializeField] private float duckPulseLeg = 0.4f;

    [Header("Duck Feature - 3x burst")]
    [SerializeField] private Image burstImage;
    [SerializeField] private Sprite[] burstSprites;
    [SerializeField] private float burstFrameTime = 0.1f;

    [Header("Duck Feature - Logo groups (one TMP text inside each)")]
    [SerializeField] private GameObject logoRespinStart;
    [SerializeField] private GameObject logoBonusRound;
    [SerializeField] private GameObject logoFreeSpinsWon;
    [SerializeField] private GameObject logoFreeSpinsLeft;
    [SerializeField] private GameObject logoFreeSpinsTotal;

    private readonly Dictionary<int, GameObject> duckObjects = new Dictionary<int, GameObject>();
    private RectTransform duckLayer;
    private Coroutine burstRoutine;
    private bool featureLogo;
    private bool dimsInUse;
    private readonly List<Image> hiddenDuckImages = new List<Image>();

    // The win holder is switched off by the normal win code; keep it on while ducks or dims are showing
    private void LateUpdate()
    {
        if ((duckObjects.Count > 0 || dimsInUse) && winAnimationParent && !winAnimationParent.activeSelf)
            winAnimationParent.SetActive(true);
    }

    private RectTransform GetDuckLayer()
    {
        if (duckLayer != null) return duckLayer;

        Transform dimParent = (duckDims != null && duckDims.Length > 0 && duckDims[0] != null) ? duckDims[0].transform.parent : null;
        Transform parent = dimParent != null ? dimParent.parent : winAnimationParent.transform;

        var go = new GameObject("DuckLayer", typeof(RectTransform));
        duckLayer = go.GetComponent<RectTransform>();
        duckLayer.SetParent(parent, false);
        if (dimParent != null) duckLayer.SetSiblingIndex(dimParent.GetSiblingIndex() + 1);
        return duckLayer;
    }

    // Adds a pulsing copy on every duck cell that does not have one yet
    internal void ShowDucks(List<List<int>> matrix, int duckId)
    {
        if (matrix == null) return;
        if (winAnimationParent) winAnimationParent.SetActive(true);

        for (int col = 0; col < matrix.Count && col < reelImagesList.Count; col++)
        {
            for (int row = 0; row < matrix[col].Count; row++)
            {
                int key = row * matrix.Count + col;
                if (matrix[col][row] != duckId || duckObjects.ContainsKey(key)) continue;

                Image source = reelImagesList[col].images[6 + row];
                source.canvasRenderer.SetAlpha(0f);
                hiddenDuckImages.Add(source);
                var go = new GameObject("Duck", typeof(RectTransform), typeof(Image));
                var rt = go.GetComponent<RectTransform>();
                rt.SetParent(GetDuckLayer(), false);
                rt.sizeDelta = source.rectTransform.rect.size;
                rt.position = source.rectTransform.TransformPoint(source.rectTransform.rect.center);

                var image = go.GetComponent<Image>();
                image.sprite = GetSymbolSprite(duckId);
                image.preserveAspect = true;
                image.raycastTarget = false;

                rt.DOScale(duckPulseScale, duckPulseLeg).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
                duckObjects[key] = go;
            }
        }
    }

    internal IEnumerator FlickerDims(List<int> reels)
    {
        dimsInUse = true;
        if (winAnimationParent) winAnimationParent.SetActive(true);

        for (int cycle = 0; cycle < 2; cycle++)
        {
            for (int flash = 0; flash < 3; flash++)
            {
                SetDims(reels, true);
                yield return new WaitForSeconds(dimFlashStep);
                SetDims(reels, false);
                yield return new WaitForSeconds(dimFlashStep);
            }
            if (cycle == 0) yield return new WaitForSeconds(dimFlashPause);
        }
        SetDims(reels, true);
    }

    private void SetDims(List<int> reels, bool on)
    {
        foreach (int col in reels)
        {
            if (col < 0 || col >= duckDims.Length || duckDims[col] == null) continue;
            if (on) duckDims[col].transform.parent.gameObject.SetActive(true);
            duckDims[col].SetActive(on);
        }
    }

    internal void HideDims()
    {
        dimsInUse = false;
        if (duckDims == null) return;
        foreach (var dim in duckDims) if (dim) dim.SetActive(false);
    }

    private void ClearDuckVisuals()
    {
        foreach (var go in duckObjects.Values)
        {
            if (go == null) continue;
            go.transform.DOKill();
            Destroy(go);
        }
        duckObjects.Clear();
        foreach (var img in hiddenDuckImages) if (img) img.canvasRenderer.SetAlpha(1f);
        hiddenDuckImages.Clear();
        HideDims();
        HideBurst();
    }

    internal IEnumerator RespinReels(List<List<int>> matrix, List<int> held, float duration, bool quick, System.Action onLanding)
    {
        isSpinning = true;
        int count = Mathf.Min(matrix.Count, reelTransforms.Length);

        spinTweens.Clear();
        for (int i = 0; i < count; i++) spinTweens.Add(null);
        for (int i = 0; i < reelCycleCount.Count; i++) reelCycleCount[i] = 0;

        AudioManager.Instance?.StopDuckSound();
        AudioManager.Instance?.PlayReelSpinLoop();
        int order = 0;
        for (int col = 0; col < count; col++)
        {
            if (held.Contains(col)) continue;
            StartReelCycleWithDelay(col, order++ * reelStartStagger);
        }

        yield return new WaitForSeconds(duration);

        bool ready = quick;
        while (!ready)
        {
            ready = true;
            for (int col = 0; col < count; col++)
                if (!held.Contains(col) && reelCycleCount[col] < minSpinCyclesBeforeStop) ready = false;
            if (!ready) yield return null;
        }

        onLanding?.Invoke();
        currentDisplayMatrix = matrix;

        float stagger = quick ? quickStopStagger : reelStopStagger;
        order = 0;
        for (int col = 0; col < count; col++)
        {
            if (held.Contains(col)) continue;
            StartCoroutine(StopSingleReel(col, matrix[col], order++ * stagger, quick));
        }

        float stopTime = quick ? quickStopDuration : stopOvershootDuration + stopSettleDuration;
        yield return new WaitForSeconds(Mathf.Max(0, order - 1) * stagger + stopTime);
        AudioManager.Instance?.StopReelSpinLoop();

        isSpinning = false;
        foreach (var tween in spinTweens) tween?.Kill();
        spinTweens.Clear();
    }

    // One border pulse on all winning line cells (the duck line is skipped), then hidden
    internal IEnumerator PulseWinCells(List<WinLine> winLines)
    {
        var cells = new HashSet<int>();
        if (winLines != null)
        {
            foreach (var line in winLines)
                if (line != null && line.lineId >= 0 && line.positions != null) cells.UnionWith(line.positions);
        }
        if (cells.Count == 0) yield break;

        KillWinTweens();
        PickWinBorder();
        yield return AnimateWinPositionsSingleLoop(cells);
        KillWinTweens();
    }

    internal void ShowBurst()
    {
        HideBurst();
        if (burstImage == null || burstSprites == null || burstSprites.Length == 0) return;
        burstImage.gameObject.SetActive(true);
        burstRoutine = StartCoroutine(BurstLoop());
    }

    private IEnumerator BurstLoop()
    {
        int frame = 0;
        while (true)
        {
            burstImage.sprite = burstSprites[frame++ % burstSprites.Length];
            yield return new WaitForSeconds(burstFrameTime);
        }
    }

    internal void HideBurst()
    {
        if (burstRoutine != null) { StopCoroutine(burstRoutine); burstRoutine = null; }
        if (burstImage) burstImage.gameObject.SetActive(false);
    }

    internal void ShowRespinStartLogo(int spins) => ShowFeatureLogo(logoRespinStart, $"3 or more bonus symbols win {spins} freespins!");
    internal void ShowBonusRoundLogo() => ShowFeatureLogo(logoBonusRound, "BONUS ROUND!!!");
    internal void ShowFreeSpinsWonLogo(int spins) => ShowFeatureLogo(logoFreeSpinsWon, $"You just won {spins} freespins!");
    internal void ShowFreeSpinsLeftLogo(int spins) => ShowFeatureLogo(logoFreeSpinsLeft, $"{Mathf.Max(0, spins)} FREESPINS LEFT. Wins pay triple!");
    internal void ShowFreeSpinsTotalLogo(double win) => ShowFeatureLogo(logoFreeSpinsTotal,
        $"YOU WON {win.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)} PRIZES IN THE BONUS ROUND!");

    private void ShowFeatureLogo(GameObject group, string content)
    {
        featureLogo = true;
        if (logoNormalText) logoNormalText.SetActive(false);
        if (logoWinText) logoWinText.SetActive(false);
        HideFeatureLogos();
        if (group == null) return;
        group.SetActive(true);
        var text = group.GetComponentInChildren<TMPro.TMP_Text>(true);
        if (text) { text.gameObject.SetActive(true); text.text = content; }
    }

    private void HideFeatureLogos()
    {
        foreach (var go in new[] { logoRespinStart, logoBonusRound, logoFreeSpinsWon, logoFreeSpinsLeft, logoFreeSpinsTotal })
            if (go) go.SetActive(false);
    }

    internal void ShowBaseLogo(double win)
    {
        featureLogo = false;
        HideFeatureLogos();
        if (win > 0) ShowLogoWinText(win);
        else ShowLogoNormalText();
    }
}

[System.Serializable]
public class ReelImages
{
    public List<Image> images = new List<Image>(16);
}


[System.Serializable]
public class ColumnOverlays
{
    [Tooltip("Row 0 = top, Row 1 = middle, Row 2 = bottom")]
    public GameObject[] rows = new GameObject[2];
}
