using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Settings panel with two tabs:
/// Audio (Master / Music / SFX volume) and Graphics (quality, resolution, display mode).
/// Opens with a pop + fade, closes faster.
/// </summary>
public class SettingsMenu : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private CanvasGroup overlay;     // dark background + panel, fades
    [SerializeField] private RectTransform window;    // the panel itself, pops
    [SerializeField] private float openTime = 0.35f;
    [SerializeField] private float closeTime = 0.18f;

    [Header("Tabs")]
    [SerializeField] private CanvasGroup audioPage;
    [SerializeField] private CanvasGroup graphicsPage;
    [SerializeField] private PolygonGraphic audioTab;
    [SerializeField] private PolygonGraphic graphicsTab;
    [SerializeField] private TMP_Text audioTabLabel;
    [SerializeField] private TMP_Text graphicsTabLabel;
    [SerializeField] private Color audioColor = new Color32(0xD9, 0xA4, 0x41, 0xFF);     // mustard
    [SerializeField] private Color graphicsColor = new Color32(0x6E, 0x8F, 0xB3, 0xFF);  // dusty blue
    [SerializeField] private Color offTabColor = new Color32(0xD6, 0xC9, 0xAD, 0xFF);   // greyish cream: visible but clearly not selected
    [SerializeField] private Color offLabelColor = new Color32(0x6B, 0x62, 0x7D, 0xFF);
    [SerializeField] private Color cream = new Color32(0xF2, 0xE6, 0xCE, 0xFF);
    [SerializeField] private Color ink = new Color32(0x2B, 0x24, 0x40, 0xFF);

    [Header("Audio")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Graphics")]
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private TMP_Dropdown displayDropdown;

    private Sequence anim;
    private Vector2Int[] resolutions;
    private Quaternion audioTabTilt, graphicsTabTilt;

    private void Awake()
    {
        audioTabTilt = audioTab.rectTransform.localRotation;
        graphicsTabTilt = graphicsTab.rectTransform.localRotation;

        // Quality levels come from Project Settings → Quality.
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));

        resolutions = GameSettings.Resolutions();
        var sizes = new List<string>();
        foreach (var r in resolutions) sizes.Add(r.x + " x " + r.y);
        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(sizes);

        displayDropdown.ClearOptions();
        displayDropdown.AddOptions(new List<string> { "Fullscreen", "Windowed" });

        masterSlider.onValueChanged.AddListener(v => GameSettings.MasterVolume = v);
        musicSlider.onValueChanged.AddListener(v => GameSettings.MusicVolume = v);
        sfxSlider.onValueChanged.AddListener(v => GameSettings.SfxVolume = v);
        qualityDropdown.onValueChanged.AddListener(i => GameSettings.Quality = i);
        resolutionDropdown.onValueChanged.AddListener(i => GameSettings.Resolution = resolutions[i]);
        displayDropdown.onValueChanged.AddListener(i => GameSettings.Fullscreen = i == 0);
    }

    public void Open()
    {
        AudioManager.Play(AudioManager.Sound.UIOpen);
        gameObject.SetActive(true);   // runs Awake the first time, so the dropdowns have their options

        // Show the saved values (without triggering the listeners).
        masterSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
        musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
        sfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
        qualityDropdown.SetValueWithoutNotify(GameSettings.Quality);
        int res = System.Array.IndexOf(resolutions, GameSettings.Resolution);
        resolutionDropdown.SetValueWithoutNotify(res >= 0 ? res : resolutions.Length - 1);
        displayDropdown.SetValueWithoutNotify(GameSettings.Fullscreen ? 0 : 1);
        SetTab(true, false);

        overlay.interactable = true;
        overlay.blocksRaycasts = true;
        overlay.alpha = 0f;
        window.localScale = Vector3.one * 0.7f;

        anim?.Kill();
        anim = DOTween.Sequence().SetUpdate(true)   // also works when the game is paused
            .Join(overlay.DOFade(1f, openTime * 0.7f))
            .Join(window.DOScale(1f, openTime).SetEase(Ease.OutBack));
    }

    public void Close()
    {
        AudioManager.Play(AudioManager.Sound.UIClose);
        PlayerPrefs.Save();
        overlay.interactable = false;   // no double clicks while closing

        anim?.Kill();
        anim = DOTween.Sequence().SetUpdate(true)
            .Join(overlay.DOFade(0f, closeTime))
            .Join(window.DOScale(0.85f, closeTime).SetEase(Ease.InQuad))
            .OnComplete(() => gameObject.SetActive(false));
    }

    public void ShowAudio() => SetTab(true, true);
    public void ShowGraphics() => SetTab(false, true);

    private bool audioShown = true;
    private readonly Dictionary<RectTransform, Vector2> rowHome = new Dictionary<RectTransform, Vector2>();

    private void SetTab(bool audio, bool animate)
    {
        RectTransform onTab = (audio ? audioTab : graphicsTab).rectTransform;
        RectTransform offTab = (audio ? graphicsTab : audioTab).rectTransform;

        // Clicking the tab that is already open: just a small bounce, the page stays.
        if (animate && audio == audioShown)
        {
            AudioManager.Play(AudioManager.Sound.UIClick, 0.05f);
            Bounce(onTab, 0.08f);
            return;
        }
        audioShown = audio;

        CanvasGroup show = audio ? audioPage : graphicsPage;
        CanvasGroup hide = audio ? graphicsPage : audioPage;
        Graphic[] tabParts = { audioTab, graphicsTab, audioTabLabel, graphicsTabLabel };
        foreach (var g in tabParts) g.DOKill();
        // Stop running tab tweens and put the tilt back (a cut-off wiggle would leave the tab crooked).
        audioTab.rectTransform.DOKill();
        graphicsTab.rectTransform.DOKill();
        audioTab.rectTransform.localRotation = audioTabTilt;
        graphicsTab.rectTransform.localRotation = graphicsTabTilt;
        hide.DOKill();
        show.DOKill();
        hide.alpha = 0f;
        hide.interactable = hide.blocksRaycasts = false;
        show.interactable = show.blocksRaycasts = true;
        ResetRows(hide);
        ResetRows(show);

        Color audioTabTo = audio ? audioColor : offTabColor;
        Color graphicsTabTo = audio ? offTabColor : graphicsColor;
        Color audioLabelTo = audio ? cream : offLabelColor;
        Color graphicsLabelTo = audio ? offLabelColor : cream;

        if (!animate)
        {
            audioTab.color = audioTabTo;
            graphicsTab.color = graphicsTabTo;
            audioTabLabel.color = audioLabelTo;
            graphicsTabLabel.color = graphicsLabelTo;
            // The selected tab sits a bit bigger.
            onTab.localScale = Vector3.one * 1.06f;
            offTab.localScale = Vector3.one * 0.94f;
            show.alpha = 1f;
            return;
        }

        AudioManager.Play(AudioManager.Sound.UISwitch);

        // Tabs: colours blend, the new tab pops up with a little wiggle, the old one settles back.
        const float blend = 0.18f;
        audioTab.DOColor(audioTabTo, blend).SetUpdate(true);
        graphicsTab.DOColor(graphicsTabTo, blend).SetUpdate(true);
        audioTabLabel.DOColor(audioLabelTo, blend).SetUpdate(true);
        graphicsTabLabel.DOColor(graphicsLabelTo, blend).SetUpdate(true);
        offTab.DOScale(0.94f, 0.2f).SetEase(Ease.OutQuad).SetUpdate(true);
        onTab.localScale = Vector3.one * 0.94f;
        onTab.DOScale(1.06f, 0.35f).SetEase(Ease.OutBack, 3f).SetUpdate(true);
        onTab.DOPunchRotation(new Vector3(0f, 0f, audio ? 6f : -6f), 0.35f, 7, 0.6f).SetUpdate(true);

        // The panel gives a tiny squash (not while it is still popping open).
        if (anim == null || !anim.IsActive())
        {
            window.DOComplete();
            window.DOPunchScale(new Vector3(0.025f, -0.02f, 0f), 0.25f, 5, 0.6f).SetUpdate(true);
        }

        // Page: fades in and its rows slide in one after another from the side of the clicked tab.
        show.alpha = 0f;
        show.DOFade(1f, 0.15f).SetUpdate(true);
        float from = audio ? -60f : 60f;
        foreach (Transform child in show.transform)
        {
            var row = (RectTransform)child;
            Vector2 home = rowHome[row];
            int rank = RowRank(show.transform, row);
            row.anchoredPosition = home + new Vector2(from, 0f);
            row.localScale = Vector3.one * 0.9f;
            float delay = 0.04f + rank * 0.05f;
            row.DOAnchorPos(home, 0.3f).SetDelay(delay).SetEase(Ease.OutBack).SetUpdate(true);
            row.DOScale(1f, 0.3f).SetDelay(delay).SetEase(Ease.OutBack).SetUpdate(true);
        }
    }

    private static void Bounce(RectTransform t, float strength)
    {
        t.DOComplete();
        t.DOPunchScale(Vector3.one * strength, 0.22f, 6, 0.6f).SetUpdate(true);
    }

    /// Stops the row tweens of a page and puts every row back where it was placed in the editor.
    private void ResetRows(CanvasGroup page)
    {
        foreach (Transform child in page.transform)
        {
            var row = (RectTransform)child;
            row.DOKill();
            if (!rowHome.ContainsKey(row)) rowHome[row] = row.anchoredPosition;
            row.anchoredPosition = rowHome[row];
            row.localScale = Vector3.one;
        }
    }

    /// Row number from the top (a label and its slider / dropdown share a row).
    private static int RowRank(Transform page, RectTransform row)
    {
        var rowsAbove = new List<float>();
        foreach (Transform other in page)
        {
            float oy = other.localPosition.y;
            if (oy <= row.localPosition.y + 15f) continue;           // same row or below
            if (!rowsAbove.Exists(y => Mathf.Abs(y - oy) < 15f)) rowsAbove.Add(oy);
        }
        return rowsAbove.Count;
    }

    private void OnDestroy()
    {
        anim?.Kill();
    }
}
