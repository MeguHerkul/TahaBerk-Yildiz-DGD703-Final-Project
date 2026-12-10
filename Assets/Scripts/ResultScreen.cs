using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// Game Over / Level Clear: after the transition, the camera shows a small separate diorama island.
/// Win: the character dances in front of the goal flag, coins and a star. Lose: it lies knocked out next to spikes.
/// The result panel pops in on the right: title, stars x/3, coins counting up, Retry and Main Menu.
/// </summary>
public class ResultScreen : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private CanvasGroup overlay;
    [SerializeField] private RectTransform panel;
    [SerializeField] private RectTransform titleTag;
    [SerializeField] private PolygonGraphic titleTagGraphic;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private RectTransform[] rows;            // stars row, coins row
    [SerializeField] private RectTransform[] starFills;
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private RectTransform[] buttons;         // Retry, Main Menu
    [SerializeField] private Color winColor = new Color32(0xD9, 0xA4, 0x41, 0xFF);   // mustard
    [SerializeField] private Color loseColor = new Color32(0xB8, 0x55, 0x3A, 0xFF);  // terracotta

    [Header("Diorama")]
    [SerializeField] private GameObject stage;
    [SerializeField] private GameObject winProps;
    [SerializeField] private GameObject loseProps;
    [SerializeField] private Transform character;             // root of the diorama character
    [SerializeField] private Animator characterAnimator;
    [SerializeField] private Transform cameraPoint;           // where the main camera goes
    [SerializeField] private Transform flag;

    [Header("Game")]
    [SerializeField] private PlayerController player;
    [SerializeField] private ThirdPersonCamera cameraFollow;

    private Sequence anim;
    private Vector3 characterStart;

    private void Awake()
    {
        overlay.gameObject.SetActive(false);
        stage.SetActive(false);
        characterStart = character.localPosition;
    }

    private void Start()
    {
        GameState.Instance.GameOver += ShowLose;
        GameState.Instance.Won += ShowWin;
    }

    private void OnDestroy()
    {
        if (GameState.Instance != null)
        {
            GameState.Instance.GameOver -= ShowLose;
            GameState.Instance.Won -= ShowWin;
        }
        anim?.Kill();
        DOTween.Kill(this);
        if (character != null) character.DOKill();
        if (flag != null) flag.DOKill();
    }

    private void ShowWin() => Show(true);
    private void ShowLose() => Show(false);

    private void Show(bool won)
    {
        AudioManager.StopMusic();
        player.Frozen = true;
        if (won)
            DOVirtual.DelayedCall(0.45f, () => { SetUpStage(true); ShowPanel(true); }).SetTarget(this);
        else if (TransitionScreen.Instance != null)
            TransitionScreen.Instance.Play(() => SetUpStage(won), () => ShowPanel(won));
        else
        {
            SetUpStage(won);
            ShowPanel(won);
        }
    }

    // Swap the view to the diorama (done while the transition covers the screen).
    private void SetUpStage(bool won)
    {
        stage.SetActive(true);
        winProps.SetActive(won);
        loseProps.SetActive(!won);

        cameraFollow.enabled = false;
        Transform cam = cameraFollow.transform;
        cam.SetPositionAndRotation(cameraPoint.position, cameraPoint.rotation);
        // Slow push-in so the picture isn't frozen.
        cam.DOMove(cameraPoint.position + cameraPoint.forward * 0.6f, 6f).SetEase(Ease.OutSine).SetTarget(this);

        character.localPosition = characterStart;
        character.localRotation = Quaternion.identity;
        if (won)
        {
            characterAnimator.Play("Win", 0, 0f);
            Dance();
            flag.DOLocalRotate(new Vector3(0f, 14f, 0f), 0.5f, RotateMode.LocalAxisAdd)
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        }
        else
        {
            characterAnimator.Play("Lose", 0, 0f);
        }
    }

    // Hop + spin, then a little side-to-side wiggle, forever.
    private void Dance()
    {
        DOTween.Sequence().SetTarget(character).SetDelay(0.4f)
            .Append(character.DOLocalJump(characterStart, 0.55f, 1, 0.55f))
            .Join(character.DOLocalRotate(new Vector3(0f, 360f, 0f), 0.55f, RotateMode.LocalAxisAdd).SetEase(Ease.OutQuad))
            .Append(character.DOLocalRotate(new Vector3(0f, -30f, 8f), 0.18f).SetEase(Ease.OutQuad))
            .Append(character.DOLocalRotate(new Vector3(0f, 30f, -8f), 0.3f).SetEase(Ease.InOutSine))
            .Append(character.DOLocalRotate(new Vector3(0f, -30f, 8f), 0.3f).SetEase(Ease.InOutSine))
            .Append(character.DOLocalRotate(Vector3.zero, 0.18f).SetEase(Ease.InQuad))
            .AppendInterval(0.15f)
            .SetLoops(-1);
    }

    private void ShowPanel(bool won)
    {
        AudioManager.Play(won ? AudioManager.Sound.Win : AudioManager.Sound.Lose);
        AudioManager.PlayResultMusic(won, won ? 1.2f : 1.5f);
        GameState s = GameState.Instance;
        titleText.text = won ? "LEVEL CLEAR!" : "GAME OVER";
        titleTagGraphic.color = won ? winColor : loseColor;
        coinsText.text = "x 0";
        foreach (var star in starFills) star.localScale = Vector3.zero;

        overlay.gameObject.SetActive(true);
        overlay.alpha = 0f;
        overlay.interactable = false;
        panel.localScale = Vector3.one * 0.6f;
        panel.localRotation = Quaternion.Euler(0, 0, 6f);
        titleTag.localScale = Vector3.zero;
        foreach (var r in rows) r.localScale = Vector3.zero;
        foreach (var b in buttons) b.localScale = Vector3.zero;

        anim?.Kill();
        anim = DOTween.Sequence().SetDelay(0.5f)
            .Append(overlay.DOFade(1f, 0.25f))
            .Join(panel.DOScale(1f, 0.5f).SetEase(Ease.OutBack))
            .Join(panel.DOLocalRotate(Vector3.zero, 0.5f).SetEase(Ease.OutBack))
            .Append(titleTag.DOScale(1f, 0.4f).SetEase(Ease.OutBack))
            .Join(titleTag.DOPunchRotation(new Vector3(0, 0, 8f), 0.5f, 6, 0.6f));
        foreach (var r in rows) anim.Append(r.DOScale(1f, 0.3f).SetEase(Ease.OutBack));

        for (int i = 0; i < starFills.Length && i < s.Stars; i++)
        {
            RectTransform star = starFills[i];
            anim.Append(star.DOScale(1.3f, 0.18f).SetEase(Ease.OutBack)).Append(star.DOScale(1f, 0.1f));
        }
        int coins = s.Coins;
        anim.Append(DOTween.To(() => 0, v => coinsText.text = "x " + v, coins, Mathf.Clamp(coins * 0.03f, 0.2f, 1.2f))
            .SetEase(Ease.OutCubic));
        anim.Append(coinsText.rectTransform.DOPunchScale(Vector3.one * 0.25f, 0.3f, 6, 0.6f));
        foreach (var b in buttons) anim.Append(b.DOScale(1f, 0.25f).SetEase(Ease.OutBack));
        anim.AppendCallback(() =>
        {
            overlay.interactable = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        });
    }

    public void Retry()
    {
        overlay.interactable = false;
        GameState.Instance.Restart();
    }

    public void MainMenu()
    {
        overlay.interactable = false;
        GameState.Instance.BackToMenu();
    }
}
