using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// A friendly guide that shows up next to a star right after the player collects it
/// (pops out of the ground with a spin). Press E to talk: it teleports the player back to the meadow.
/// </summary>
public class GuideNPC : MonoBehaviour
{
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private Transform model;
    [SerializeField] private Transform prompt;            // the floating "E"
    [SerializeField] private string npcName = "Pip";
    [SerializeField] private Texture portrait;            // face shown in the dialogue box
    [SerializeField] private GameObject star;             // the star of this route (destroyed once collected)
    [SerializeField] private Transform returnPoint;       // where the player is sent back to
    [SerializeField] private float appearDelay = 0.3f;
    [SerializeField, TextArea] private string[] lines =
    {
        "You got it! Nice jumping out there.",
        "No need to walk all the way back. Hold on tight, I'll send you to the meadow!"
    };

    private InputAction interactAction;
    private Transform cam;
    private PlayerController player;
    private Collider[] colliders;
    private Vector3 modelScale;
    private Vector3 modelPosition;
    private bool appeared;
    private bool playerNear;
    private float starGoneTime = -1f;

    private void Awake()
    {
        interactAction = actions.FindActionMap("Player", true).FindAction("Interact", true);
        cam = Camera.main.transform;
        prompt.localScale = Vector3.zero;
        modelScale = model.localScale;
        modelPosition = model.localPosition;

        // Hidden until the star is taken.
        colliders = GetComponents<Collider>();
        foreach (var c in colliders) c.enabled = false;
        model.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!appeared)
        {
            if (star != null) return;
            if (starGoneTime < 0f) starGoneTime = Time.time;
            if (Time.time - starGoneTime >= appearDelay) Appear();
            return;
        }

        // Teleporting doesn't fire OnTriggerExit, so also check the distance.
        if (playerNear && Vector3.Distance(player.transform.position, transform.position) > 6f)
        {
            playerNear = false;
            ShowPrompt(false);
        }

        DialogueUI ui = DialogueUI.Instance;
        if (!playerNear || ui == null || ui.IsOpen || ui.LastClosedFrame == Time.frameCount) return;
        if (interactAction.WasPressedThisFrame()) Talk();
    }

    private void LateUpdate()
    {
        prompt.rotation = cam.rotation;
    }

    private void Appear()
    {
        appeared = true;
        AudioManager.Play(AudioManager.Sound.Pop);
        model.gameObject.SetActive(true);
        foreach (var c in colliders) c.enabled = true;

        // Pops out of the ground: grows, jumps and spins once, then lands with a squash.
        model.localScale = Vector3.zero;
        model.localPosition = modelPosition + Vector3.down * 0.4f;
        DOTween.Sequence()
            .Join(model.DOScale(modelScale, 0.45f).SetEase(Ease.OutBack))
            .Join(model.DOLocalJump(modelPosition, 1.1f, 1, 0.6f))
            .Join(model.DOLocalRotate(new Vector3(0f, 360f, 0f), 0.6f, RotateMode.LocalAxisAdd).SetEase(Ease.OutQuad))
            .Append(model.DOPunchScale(new Vector3(0.25f, -0.25f, 0.25f), 0.3f, 5, 0.5f))
            .OnComplete(StartIdle)
            .SetTarget(model);
    }

    private void StartIdle()
    {
        // Gentle "breathing" so the guide feels alive.
        model.DOScaleY(modelScale.y * 1.04f, 0.9f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        if (playerNear) ShowPrompt(true);
    }

    private void Talk()
    {
        ShowPrompt(false);

        // Turn to the player and hop.
        Vector3 toPlayer = player.transform.position - transform.position;
        toPlayer.y = 0f;
        if (toPlayer.sqrMagnitude > 0.01f)
            transform.DORotateQuaternion(Quaternion.LookRotation(toPlayer), 0.25f);
        model.DOPunchPosition(Vector3.up * 0.25f, 0.35f, 2, 0.5f);

        DialogueUI.Instance.Show(npcName, portrait, lines, () =>
            DialogueUI.Instance.FadeThrough(() =>
            {
                player.TeleportTo(returnPoint.position, returnPoint.eulerAngles.y);
                player.SetSpawnPoint(returnPoint.position);
            }));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerController p)) return;
        player = p;
        playerNear = true;
        if (DialogueUI.Instance == null || !DialogueUI.Instance.IsOpen) ShowPrompt(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerNear = false;
        ShowPrompt(false);
    }

    private void ShowPrompt(bool show)
    {
        prompt.DOKill();
        prompt.DOScale(show ? 1f : 0f, 0.2f).SetEase(show ? Ease.OutBack : Ease.InQuad);
    }

    private void OnDestroy()
    {
        prompt.DOKill();
        model.DOKill();
        transform.DOKill();
    }
}
