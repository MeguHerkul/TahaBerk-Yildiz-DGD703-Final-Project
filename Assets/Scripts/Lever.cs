using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

/// <summary>
/// Lever: when the player is close, an "E" appears above it. Pressing E (Interact) pulls the lever once
/// and fires onPulled.
/// </summary>
[RequireComponent(typeof(Collider))]
public class Lever : MonoBehaviour
{
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private Transform model;
    [SerializeField] private Transform handle;        // only this part swings
    [SerializeField] private Transform prompt;        // the floating "E"
    [SerializeField] private UnityEvent onPulled;

    private InputAction interactAction;
    private bool playerNear;
    private bool pulled;
    private Transform cam;

    private void Awake()
    {
        interactAction = actions.FindActionMap("Player", true).FindAction("Interact", true);
        cam = Camera.main.transform;
        prompt.localScale = Vector3.zero;
    }

    private void Update()
    {
        // Teleporting / respawning doesn't fire OnTriggerExit, so also check the distance.
        if (playerNear && Vector3.Distance(playerT.position, transform.position) > 5f)
        {
            playerNear = false;
            ShowPrompt(false);
        }
        if (playerNear && !pulled && interactAction.WasPressedThisFrame()) Pull();
    }

    private Transform playerT;

    private void LateUpdate()
    {
        prompt.rotation = cam.rotation;   // always face the camera
    }

    private void Pull()
    {
        pulled = true;
        ShowPrompt(false);
        AudioManager.Play(AudioManager.Sound.Lever);
        Transform swing = handle != null ? handle : model;
        swing.DOLocalRotate(new Vector3(0f, 0f, -55f), 0.35f, RotateMode.LocalAxisAdd).SetEase(Ease.OutBack);
        model.DOPunchScale(Vector3.one * 0.12f, 0.35f, 6, 0.5f);
        onPulled.Invoke();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerT = other.transform;
        playerNear = true;
        if (!pulled) ShowPrompt(true);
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
        if (handle != null) handle.DOKill();
    }
}
