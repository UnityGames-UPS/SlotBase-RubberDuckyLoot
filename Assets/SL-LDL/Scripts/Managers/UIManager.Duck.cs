using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public partial class UIManager
{
    [Header("Duck Features")]
    [Tooltip("Big lights around the slot, on during free spins. Can stay empty until the art is ready.")]
    [SerializeField] private GameObject duckLights;

    [Header("Duck Lights Animation")]
    [Tooltip("Seconds for a light to travel once around the whole ring")]
    [SerializeField] private float duckLightsLapSeconds = 6f;
    [Tooltip("Seconds for one full trip through the rainbow")]
    [SerializeField] private float duckLightsHueSeconds = 4f;
    [Tooltip("1 = the whole rainbow shows around the ring at once, 0 = all lights share one colour")]
    [Range(0f, 1f)]
    [SerializeField] private float duckLightsHueSpread = 1f;

    private bool duckLightsReady;
    private Image[] duckLightImages;
    private RectTransform[] duckLightRects;
    private Vector2[] duckLightHome;
    private Color[] duckLightBaseColor;
    private float[] duckLightStartDistance;
    private float duckLightsTotalLength;
    private float duckLightsLap;
    private float duckLightsHue;
    private Tween duckLightsLapTween;
    private Tween duckLightsHueTween;

    internal void SetDuckLights(bool on)
    {
        if (duckLights) duckLights.SetActive(on);
        if (on) StartDuckLightsAnimation();
        else StopDuckLightsAnimation();
    }

    internal void ShowDuckStart()
    {
        CloseAutoPlayPanelImmediate();
        if (isSettingsPanelOpen) CloseSettingsPanelImmediate();
        SetFreeGamesControlsLocked(true);
        SetDuckLights(true);
        HideDuckSpinButtons();
        SetButtonActive(freeGamesStartButton, freeGamesStartButtonPortrait, true);
        SetButtonInteractable(freeGamesStartButton, freeGamesStartButtonPortrait, true);
    }

    internal void ShowDuckTake()
    {
        HideDuckSpinButtons();
        SetButtonActive(freeGamesTakeButton, freeGamesTakeButtonPortrait, true);
        SetButtonInteractable(freeGamesTakeButton, freeGamesTakeButtonPortrait, true);
    }

    // The lights are the children of Duck Lights, in order (1 to 24). Their scene positions are the track.
    private bool CacheDuckLights()
    {
        if (duckLightImages != null) return duckLightsReady;
        if (duckLights == null) return false;

        var images = new List<Image>();
        for (int i = 0; i < duckLights.transform.childCount; i++)
        {
            var img = duckLights.transform.GetChild(i).GetComponent<Image>();
            if (img != null) images.Add(img);
        }

        duckLightImages = images.ToArray();
        int n = duckLightImages.Length;
        duckLightRects = new RectTransform[n];
        duckLightHome = new Vector2[n];
        duckLightBaseColor = new Color[n];
        duckLightStartDistance = new float[n + 1];

        for (int i = 0; i < n; i++)
        {
            duckLightRects[i] = duckLightImages[i].rectTransform;
            duckLightHome[i] = duckLightRects[i].anchoredPosition;
            duckLightBaseColor[i] = duckLightImages[i].color;
        }

        // distance of each light along the closed ring, measured from light 1
        float total = 0f;
        for (int i = 0; i < n; i++)
        {
            duckLightStartDistance[i] = total;
            total += Vector2.Distance(duckLightHome[i], duckLightHome[(i + 1) % n]);
        }
        duckLightStartDistance[n] = total;
        duckLightsTotalLength = total;

        duckLightsReady = n > 1 && total > 0.01f;
        return duckLightsReady;
    }

    private void StartDuckLightsAnimation()
    {
        StopDuckLightsAnimation();
        if (!CacheDuckLights()) return;

        duckLightsLap = 0f;
        duckLightsHue = 0f;
        UpdateDuckLightsPosition();
        UpdateDuckLightsColor();

        duckLightsLapTween = DOTween.To(() => duckLightsLap, v => { duckLightsLap = v; UpdateDuckLightsPosition(); },
                1f, Mathf.Max(0.1f, duckLightsLapSeconds))
            .SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);

        duckLightsHueTween = DOTween.To(() => duckLightsHue, v => { duckLightsHue = v; UpdateDuckLightsColor(); },
                1f, Mathf.Max(0.1f, duckLightsHueSeconds))
            .SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
    }

    private void StopDuckLightsAnimation()
    {
        duckLightsLapTween?.Kill();
        duckLightsLapTween = null;
        duckLightsHueTween?.Kill();
        duckLightsHueTween = null;

        if (!duckLightsReady) return;
        for (int i = 0; i < duckLightImages.Length; i++)
        {
            duckLightRects[i].anchoredPosition = duckLightHome[i];
            duckLightImages[i].color = duckLightBaseColor[i];
        }
    }

    // Every light glides along the ring at the same constant speed; light 24 slides round into light 1's spot
    private void UpdateDuckLightsPosition()
    {
        int n = duckLightRects.Length;
        float total = duckLightsTotalLength;

        for (int i = 0; i < n; i++)
        {
            float d = Mathf.Repeat(duckLightStartDistance[i] + duckLightsLap * total, total);
            int k = 0;
            while (k < n - 1 && duckLightStartDistance[k + 1] <= d) k++;

            float segLength = duckLightStartDistance[k + 1] - duckLightStartDistance[k];
            float t = segLength > 0.0001f ? (d - duckLightStartDistance[k]) / segLength : 0f;
            duckLightRects[i].anchoredPosition = Vector2.Lerp(duckLightHome[k], duckLightHome[(k + 1) % n], t);
        }
    }

    // Rainbow colours, the alpha of each light stays as it is in the scene
    private void UpdateDuckLightsColor()
    {
        int n = duckLightImages.Length;
        for (int i = 0; i < n; i++)
        {
            float hue = Mathf.Repeat(duckLightsHue + duckLightsHueSpread * i / n, 1f);
            Color c = Color.HSVToRGB(hue, 1f, 1f);
            c.a = duckLightBaseColor[i].a;
            duckLightImages[i].color = c;
        }
    }

    private void HideDuckSpinButtons()
    {
        SetButtonActive(spinButton, spinButtonPortrait, false);
        SetButtonActive(stopButton, stopButtonPortrait, false);
        SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);
    }
}
