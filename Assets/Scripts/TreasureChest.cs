using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Treasure chest: when the player is close an "E" appears. Pressing E opens the lid
/// and the hidden reward (a star) jumps out of the chest.
/// </summary>
[RequireComponent(typeof(Collider))]
public class TreasureChest : MonoBehaviour
{
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private Transform model;          // the chest model, has a child called "lid"
    [SerializeField] private Transform prompt;         // the floating "E"
    [SerializeField] private GameObject reward;        // starts hidden inside the chest
    [SerializeField] private float rewardHeight = 1.2f;

    private InputAction interactAction;
    private Transform hinge;
    private Transform cam;
    private bool playerNear;
    private bool opened;

    private void Awake()
    {
        interactAction = actions.FindActionMap("Player", true).FindAction("Interact", true);
        cam = Camera.main.transform;
        prompt.localScale = Vector3.zero;
        reward.SetActive(false);

        // The lid's own pivot isn't at its hinge, so make a hinge at the lid's back-bottom edge.
        Transform lid = FindChild(model, "lid");
        Bounds b = lid.GetComponentInChildren<Renderer>().bounds;
        Vector3 back = model.InverseTransformPoint(b.center);
        Vector3 local = model.InverseTransformVector(b.extents);
        hinge = new GameObject("LidHinge").transform;
        hinge.SetParent(model, false);
        hinge.localPosition = new Vector3(back.x, back.y - Mathf.Abs(local.y), back.z - Mathf.Abs(local.z));
        lid.SetParent(hinge, true);
    }

    private void Update()
    {
        // Teleporting / respawning doesn't fire OnTriggerExit, so also check the distance.
        if (playerNear && Vector3.Distance(playerT.position, transform.position) > 5f)
        {
            playerNear = false;
            ShowPrompt(false);
        }
        if (playerNear && !opened && interactAction.WasPressedThisFrame()) Open();
    }

    private Transform playerT;

    private void LateUpdate()
    {
        prompt.rotation = cam.rotation;
    }

    private void Open()
    {
        opened = true;
        ShowPrompt(false);
        AudioManager.Play(AudioManager.Sound.Chest);

        model.DOPunchScale(new Vector3(0.15f, -0.15f, 0.15f), 0.3f, 6, 0.5f);
        hinge.DOLocalRotate(new Vector3(-110f, 0f, 0f), 0.45f, RotateMode.LocalAxisAdd).SetEase(Ease.OutBack).SetDelay(0.1f);

        // The star jumps out of the chest and grows.
        Transform r = reward.transform;
        Vector3 target = r.position + Vector3.up * rewardHeight;
        r.position = transform.position + Vector3.up * 0.3f;
        r.localScale = Vector3.zero;
        reward.SetActive(true);
        r.DOMove(target, 0.6f).SetEase(Ease.OutBack).SetDelay(0.25f);
        r.DOScale(1f, 0.5f).SetEase(Ease.OutBack).SetDelay(0.25f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerT = other.transform;
        playerNear = true;
        if (!opened) ShowPrompt(true);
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

    private static Transform FindChild(Transform parent, string name)
    {
        foreach (Transform t in parent.GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t;
        return null;
    }

    private void OnDestroy()
    {
        prompt.DOKill();
        model.DOKill();
        if (hinge != null) hinge.DOKill();
    }
}
