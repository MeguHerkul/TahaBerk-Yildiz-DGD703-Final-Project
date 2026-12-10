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

    private void Awake()
    {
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

    private void SetTab(bool audio, bool animate)
    {
        if (animate) AudioManager.Play(AudioManager.Sound.UISwitch);
        audioTab.color = audio ? audioColor : offTabColor;
        graphicsTab.color = audio ? offTabColor : graphicsColor;
        audioTabLabel.color = audio ? cream : offLabelColor;
        graphicsTabLabel.color = audio ? offLabelColor : cream;
        // The selected tab sits a bit bigger and higher.
        audioTab.rectTransform.localScale = Vector3.one * (audio ? 1.06f : 0.94f);
        graphicsTab.rectTransform.localScale = Vector3.one * (audio ? 0.94f : 1.06f);

        CanvasGroup show = audio ? audioPage : graphicsPage;
        CanvasGroup hide = audio ? graphicsPage : audioPage;
        hide.DOKill();
        hide.alpha = 0f;
        hide.interactable = hide.blocksRaycasts = false;
        show.interactable = show.blocksRaycasts = true;
        show.DOKill();
        if (!animate) { show.alpha = 1f; return; }

        show.alpha = 0f;
        show.DOFade(1f, 0.2f).SetUpdate(true);
        RectTransform tab = (audio ? audioTab : graphicsTab).rectTransform;
        tab.DOKill(true);
        tab.DOPunchScale(Vector3.one * 0.12f, 0.25f, 6, 0.6f).SetUpdate(true);
    }

    private void OnDestroy()
    {
        anim?.Kill();
    }
}
