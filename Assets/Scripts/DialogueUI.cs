using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Dialogue box at the bottom of the screen: pops in, types the text letter by letter,
/// E skips the typing / goes to the next line. Also has a full-screen fade used for teleporting.
/// The player can't move while the box is open.
/// </summary>
public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }

    [SerializeField] private InputActionAsset actions;
    [SerializeField] private CanvasGroup box;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private RectTransform nextHint;     // little "E" that bobs when the line is done
    [SerializeField] private RawImage portrait;          // face of the speaker
    [SerializeField] private RectTransform portraitFrame;
    [SerializeField] private CanvasGroup fader;          // full-screen colour for teleports
    [SerializeField] private float charsPerSecond = 45f;

    public bool IsOpen { get; private set; }
    public int LastClosedFrame { get; private set; } = -1;

    private InputAction interactAction;
    private PlayerController player;
    private string[] lines;
    private int index;
    private Action onDone;
    private Tween typing;
    private int openedFrame;

    private void Awake()
    {
        Instance = this;
        interactAction = actions.FindActionMap("Player", true).FindAction("Interact", true);
        player = FindFirstObjectByType<PlayerController>();
        box.alpha = 0f;
        box.gameObject.SetActive(false);
        fader.alpha = 0f;
        fader.blocksRaycasts = false;
        nextHint.DOAnchorPosY(8f, 0.45f).SetRelative().SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    public void Show(string speaker, Texture face, string[] dialogueLines, Action whenDone)
    {
        lines = dialogueLines;
        onDone = whenDone;
        index = 0;
        IsOpen = true;
        openedFrame = Time.frameCount;
        player.Frozen = true;

        nameText.text = speaker;
        portraitFrame.gameObject.SetActive(face != null);
        portrait.texture = face;

        // Bubble drops in from the top with a little wobble, the portrait pops in right after.
        box.gameObject.SetActive(true);
        box.DOKill();
        box.transform.DOKill();
        portraitFrame.DOKill();
        box.transform.localScale = Vector3.one * 0.7f;
        box.transform.localRotation = Quaternion.Euler(0f, 0f, 3f);
        box.DOFade(1f, 0.15f);
        box.transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack);
        box.transform.DOLocalRotate(Vector3.zero, 0.4f).SetEase(Ease.OutBack);
        portraitFrame.localScale = Vector3.zero;
        portraitFrame.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetDelay(0.12f);
        ShowLine();
    }

    private void Update()
    {
        if (!IsOpen || Time.frameCount == openedFrame || !interactAction.WasPressedThisFrame()) return;

        if (typing != null && typing.IsActive() && typing.IsPlaying())
        {
            typing.Complete();     // first press: show the whole line
            return;
        }
        index++;
        if (index < lines.Length) ShowLine();
        else Close();
    }

    private void ShowLine()
    {
        string line = lines[index];
        AudioManager.Play(AudioManager.Sound.Dialogue, 0.05f);
        bodyText.text = line;
        bodyText.maxVisibleCharacters = 0;
        nextHint.gameObject.SetActive(false);
        typing?.Kill();
        typing = DOTween.To(() => 0, v => bodyText.maxVisibleCharacters = v, line.Length, line.Length / charsPerSecond)
            .SetEase(Ease.Linear)
            .OnComplete(() => nextHint.gameObject.SetActive(true));
        bodyText.transform.DOKill(true);
        bodyText.transform.DOPunchScale(Vector3.one * 0.03f, 0.2f, 4, 0.5f);
        portraitFrame.DOKill(true);
        portraitFrame.DOPunchRotation(new Vector3(0f, 0f, 8f), 0.35f, 6, 0.5f);   // the speaker "talks"
    }

    private void Close()
    {
        IsOpen = false;
        LastClosedFrame = Time.frameCount;
        player.Frozen = false;
        box.DOKill();
        box.transform.DOKill();
        box.DOFade(0f, 0.15f);
        box.transform.DOScale(0.85f, 0.15f).SetEase(Ease.InQuad)
            .OnComplete(() => box.gameObject.SetActive(false));
        Action done = onDone;
        onDone = null;
        done?.Invoke();
    }

    /// <summary>Fade the screen out, run "middle" (e.g. move the player), fade back in.</summary>
    public void FadeThrough(Action middle)
    {
        AudioManager.Play(AudioManager.Sound.Teleport);
        player.Frozen = true;
        if (TransitionScreen.Instance != null)
        {
            // The running-character transition instead of a plain fade.
            TransitionScreen.Instance.Play(middle, () => player.Frozen = false);
            return;
        }
        fader.DOKill();
        DOTween.Sequence()
            .Append(fader.DOFade(1f, 0.35f))
            .AppendCallback(() => middle?.Invoke())
            .AppendInterval(0.35f)
            .Append(fader.DOFade(0f, 0.45f))
            .OnComplete(() => player.Frozen = false)
            .SetTarget(fader);
    }

    private void OnDestroy()
    {
        typing?.Kill();
        nextHint.DOKill();
        box.DOKill();
        box.transform.DOKill();
        portraitFrame.DOKill();
        fader.DOKill();
        if (Instance == this) Instance = null;
    }
}
