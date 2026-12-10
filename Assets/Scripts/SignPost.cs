using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Sign at a route entrance: press E to read the area's name and a short tip in the dialogue box.
/// </summary>
public class SignPost : MonoBehaviour
{
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private Transform prompt;            // the floating "E"
    [SerializeField] private string title = "Area";
    [SerializeField, TextArea] private string[] lines = { "..." };

    private InputAction interactAction;
    private Transform cam;
    private bool playerNear;
    private Transform playerT;

    private void Awake()
    {
        interactAction = actions.FindActionMap("Player", true).FindAction("Interact", true);
        cam = Camera.main.transform;
        prompt.localScale = Vector3.zero;
    }

    private void Update()
    {
        // Teleporting / respawning doesn't fire OnTriggerExit, so also check the distance.
        if (playerNear && Vector3.Distance(playerT.position, transform.position) > 4f)
        {
            playerNear = false;
            ShowPrompt(false);
        }

        DialogueUI ui = DialogueUI.Instance;
        if (!playerNear || ui == null || ui.IsOpen || ui.LastClosedFrame == Time.frameCount) return;
        if (!interactAction.WasPressedThisFrame()) return;

        ShowPrompt(false);
        transform.DOKill(true);
        transform.DOPunchRotation(new Vector3(0f, 0f, 6f), 0.4f, 6, 0.5f);
        ui.Show(title, null, lines, () => ShowPrompt(playerNear));
    }

    private void LateUpdate()
    {
        prompt.rotation = cam.rotation;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerT = other.transform;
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
        transform.DOKill();
    }
}
