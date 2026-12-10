using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// ESC (or Start on a gamepad) pauses the game: time stops, the mouse is freed
/// and the Resume / Settings / Main Menu buttons slide in one after another.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    [SerializeField] private CanvasGroup overlay;
    [SerializeField] private RectTransform title;
    [SerializeField] private RectTransform[] buttons;
    [SerializeField] private SettingsMenu settings;
    [SerializeField] private PlayerController player;
    [SerializeField] private ThirdPersonCamera cameraFollow;
    [SerializeField] private RawImage blur;   // blurred picture of the game behind the menu

    private RenderTexture blurTexture;

    private Sequence anim;
    private Vector2[] buttonPositions;
    private Vector2 titlePosition;

    private void Awake()
    {
        IsPaused = false;
        buttonPositions = new Vector2[buttons.Length];
        for (int i = 0; i < buttons.Length; i++) buttonPositions[i] = buttons[i].anchoredPosition;
        titlePosition = title.anchoredPosition;
        overlay.gameObject.SetActive(false);
    }

    private void Update()
    {
        bool pressed = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                       || (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);
        if (!pressed) return;

        if (settings != null && settings.gameObject.activeSelf) { settings.Close(); return; }
        if (IsPaused) Resume();
        else if (!GameState.Instance.IsOver) Pause();
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        player.Frozen = true;
        cameraFollow.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        AudioManager.Play(AudioManager.Sound.UIOpen);
        StartCoroutine(Open());
    }

    private IEnumerator Open()
    {
        // Take a picture of the game first (before the menu is on screen), then blur it by shrinking it.
        if (blur != null)
        {
            yield return new WaitForEndOfFrame();
            Texture2D shot = ScreenCapture.CaptureScreenshotAsTexture();
            int w = Mathf.Max(1, shot.width / 6), h = Mathf.Max(1, shot.height / 6);
            var small = RenderTexture.GetTemporary(shot.width / 3, shot.height / 3);
            var smaller = RenderTexture.GetTemporary(Mathf.Max(1, w / 2), Mathf.Max(1, h / 2));
            if (blurTexture == null || blurTexture.width != w || blurTexture.height != h)
            {
                if (blurTexture != null) blurTexture.Release();
                blurTexture = new RenderTexture(w, h, 0) { filterMode = FilterMode.Bilinear };
            }
            small.filterMode = smaller.filterMode = FilterMode.Bilinear;
            Graphics.Blit(shot, small);
            Graphics.Blit(small, smaller);
            Graphics.Blit(smaller, blurTexture);
            RenderTexture.ReleaseTemporary(small);
            RenderTexture.ReleaseTemporary(smaller);
            Destroy(shot);
            blur.texture = blurTexture;
            blur.color = new Color(0.72f, 0.69f, 0.8f, 1f);   // a bit darker and cooler so the buttons stand out
        }
        if (!IsPaused) yield break;

        overlay.gameObject.SetActive(true);
        overlay.interactable = true;
        overlay.alpha = 0f;
        title.anchoredPosition = titlePosition + new Vector2(0, 160);

        anim?.Kill();
        anim = DOTween.Sequence().SetUpdate(true)
            .Join(overlay.DOFade(1f, 0.2f))
            .Join(title.DOAnchorPos(titlePosition, 0.45f).SetEase(Ease.OutBack));
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].anchoredPosition = buttonPositions[i] + new Vector2(-700, 0);
            anim.Insert(0.08f + i * 0.07f, buttons[i].DOAnchorPos(buttonPositions[i], 0.4f).SetEase(Ease.OutBack));
        }
    }

    public void Resume()
    {
        if (!IsPaused) return;
        AudioManager.Play(AudioManager.Sound.UIClose);
        overlay.interactable = false;
        anim?.Kill();
        anim = DOTween.Sequence().SetUpdate(true)
            .Join(overlay.DOFade(0f, 0.15f))
            .OnComplete(() =>
            {
                overlay.gameObject.SetActive(false);
                IsPaused = false;
                Time.timeScale = 1f;
                player.Frozen = DialogueUI.Instance != null && DialogueUI.Instance.IsOpen;
                cameraFollow.enabled = true;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            });
    }

    public void OpenSettings()
    {
        settings.Open();
    }

    public void MainMenu()
    {
        overlay.interactable = false;
        Time.timeScale = 1f;
        IsPaused = false;
        GameState.Instance.SaveProgress(player.SpawnPoint);   // Continue starts from the last checkpoint
        GameState.Instance.BackToMenu();
    }

    private void OnDestroy()
    {
        anim?.Kill();
        if (blurTexture != null) blurTexture.Release();
        IsPaused = false;
        Time.timeScale = 1f;
    }
}
