using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Third-person camera that orbits the player with the mouse.
/// It moves closer when an island is between the camera and the player.
/// </summary>
public class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private float distance = 5f;
    [SerializeField] private float height = 0.8f;          // looks a bit above the player's feet
    [SerializeField] private float sensitivity = 0.12f;
    [SerializeField] private float minPitch = -20f;
    [SerializeField] private float maxPitch = 65f;
    [SerializeField] private float followSmooth = 12f;
    [SerializeField] private float collisionRadius = 0.2f;

    private InputAction lookAction;
    private float yaw;
    private float pitch = 20f;
    private Vector3 focus;
    private float currentDistance;
    private const float zoomOutSmooth = 4f;

    private void Awake()
    {
        lookAction = actions.FindActionMap("Player", true).FindAction("Look", true);
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        yaw = target.eulerAngles.y;
        focus = target.position + Vector3.up * height;
        currentDistance = distance;
    }

    private void OnEnable() => lookAction.Enable();

    /// <summary>Jump straight behind the target (after a teleport) instead of flying there.</summary>
    public void Snap()
    {
        yaw = target.eulerAngles.y;
        pitch = 20f;
        focus = target.position + Vector3.up * height;
        currentDistance = distance;
    }

    private void LateUpdate()
    {
        Vector2 look = lookAction.ReadValue<Vector2>();
        yaw += look.x * sensitivity;
        pitch = Mathf.Clamp(pitch - look.y * sensitivity, minPitch, maxPitch);

        focus = Vector3.Lerp(focus, target.position + Vector3.up * height, followSmooth * Time.deltaTime);
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 back = rotation * Vector3.back;

        // Don't go inside islands: stop the camera in front of whatever is in the way.
        // Triggers (coins, traps, checkpoints) are invisible areas, so they are ignored.
        float wanted = distance;
        if (Physics.SphereCast(focus, collisionRadius, back, out RaycastHit hit, distance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            wanted = Mathf.Max(hit.distance - 0.1f, 0.5f);
        }

        // Move in at once (so we never see inside a wall), move back out slowly (no popping).
        currentDistance = wanted < currentDistance
            ? wanted
            : Mathf.Lerp(currentDistance, wanted, zoomOutSmooth * Time.deltaTime);

        transform.SetPositionAndRotation(focus + back * currentDistance + Juice.CameraOffset, rotation);
    }
}
