using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public partial class SlotView
{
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
