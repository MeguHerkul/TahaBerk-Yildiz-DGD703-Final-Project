using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Player movement: walk with WASD (relative to the camera), sprint with Left Shift, jump with Space.
/// Rides along on moving platforms, respawns at the last checkpoint when hurt or after falling.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionAsset actions;

    [Header("Move")]
    [SerializeField] private float walkSpeed = 3.5f;
    [SerializeField] private float sprintSpeed = 6f;
    [SerializeField] private float acceleration = 25f;   // how fast the speed changes
    [SerializeField] private float turnSpeed = 720f;     // degrees per second

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 1.4f;
    [SerializeField] private float gravity = -25f;
    [SerializeField] private float coyoteTime = 0.12f;   // can still jump just after leaving a ledge
    [SerializeField] private float jumpBuffer = 0.12f;   // Space pressed just before landing still counts

    [Header("Visual")]
    [SerializeField] private Transform model;
    [SerializeField] private Animator animator;
    [SerializeField] private float fallLimit = -15f;     // below this height the player respawns
    [SerializeField] private ParticleSystem runDust;     // little puffs behind the feet while running
    [SerializeField] private float dustMinSpeed = 2.5f;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int GroundedHash = Animator.StringToHash("Grounded");
    private static readonly int JumpHash = Animator.StringToHash("Jump");

    private CharacterController controller;
    private InputActionMap playerMap;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction sprintAction;
    private Transform cam;

    private Vector3 horizontal;   // current ground velocity
    private float vertical;       // current up/down velocity
    private float lastGroundedTime = -1f;
    private float lastJumpPressTime = -1f;
    private bool wasGrounded = true;
    private Vector3 spawnPoint;
    private Mover groundMover;     // moving platform we stood on in the last move
    private float hurtCooldown;    // short safe time after getting hurt

    /// <summary>True while a dialogue or a teleport is running: the player can't move.</summary>
    public bool Frozen { get; set; }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerMap = actions.FindActionMap("Player", true);
        moveAction = playerMap.FindAction("Move", true);
        jumpAction = playerMap.FindAction("Jump", true);
        sprintAction = playerMap.FindAction("Sprint", true);
        cam = Camera.main.transform;
        spawnPoint = transform.position;
    }

    private void Start()
    {
        // Continue: start at the saved checkpoint.
        if (GameState.Instance != null && GameState.Instance.Continued)
        {
            spawnPoint = GameState.Instance.LoadedCheckpoint;
            TeleportTo(spawnPoint, transform.eulerAngles.y);
        }
    }

    public Vector3 SpawnPoint => spawnPoint;

    private void OnEnable() => playerMap.Enable();
    private void OnDisable() => playerMap.Disable();

    private void Update()
    {
        float dt = Time.deltaTime;
        hurtCooldown -= dt;

        // "On the ground" comes from last frame's move (read it before anything moves us).
        bool grounded = controller.isGrounded;
        float fallSpeed = -vertical;   // speed we hit the ground with (before it gets reset below)

        // Ride along with the moving platform: shift by exactly what the platform moved this frame.
        // (Platforms move earlier in the frame, see Mover.) We move the transform directly so this
        // extra step doesn't change the grounded check.
        if (groundMover != null)
        {
            transform.position += groundMover.Delta;
        }
        groundMover = null;
        Physics.SyncTransforms();   // colliders of the platforms (and us) are now up to date

        if (grounded)
        {
            lastGroundedTime = Time.time;
            if (vertical < 0f) vertical = -2f;   // keeps the player pressed to the ground
            if (!wasGrounded) OnLand(fallSpeed);
        }
        wasGrounded = grounded;

        // Input direction relative to the camera (no input while talking / teleporting).
        Vector2 input = Frozen ? Vector2.zero : moveAction.ReadValue<Vector2>();
        Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        Vector3 wish = forward * input.y + right * input.x;
        if (wish.sqrMagnitude > 1f) wish.Normalize();

        // Jump (with coyote time and jump buffer).
        if (!Frozen && jumpAction.WasPressedThisFrame()) lastJumpPressTime = Time.time;
        if (Time.time - lastJumpPressTime <= jumpBuffer && Time.time - lastGroundedTime <= coyoteTime)
        {
            Jump();
        }

        float targetSpeed = sprintAction.IsPressed() ? sprintSpeed : walkSpeed;
        horizontal = Vector3.MoveTowards(horizontal, wish * targetSpeed, acceleration * dt);
        vertical += gravity * dt;

        // Face the direction we move in.
        if (horizontal.sqrMagnitude > 0.01f)
        {
            Quaternion look = Quaternion.LookRotation(horizontal);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, look, turnSpeed * dt);
        }

        controller.Move((horizontal + Vector3.up * vertical) * dt);

        if (transform.position.y < fallLimit) Hurt();


        if (runDust != null)
        {
            var emission = runDust.emission;
            emission.enabled = controller.isGrounded && horizontal.magnitude > dustMinSpeed;
        }

        animator.SetFloat(SpeedHash, horizontal.magnitude, 0.08f, dt);
        animator.SetBool(GroundedHash, controller.isGrounded);
    }

    private void Jump()
    {
        vertical = Mathf.Sqrt(jumpHeight * -2f * gravity);
        lastJumpPressTime = -1f;
        lastGroundedTime = -1f;
        animator.SetTrigger(JumpHash);
        Squash(new Vector3(-0.12f, 0.25f, -0.12f), 0.25f);
        AudioManager.Play(AudioManager.Sound.Jump, 0.06f);
    }

    /// <summary>Jump pads call this: throws the player up to the given height.</summary>
    public void Launch(float height)
    {
        vertical = Mathf.Sqrt(height * -2f * gravity);
        lastJumpPressTime = -1f;
        lastGroundedTime = -1f;
        animator.SetTrigger(JumpHash);
        Squash(new Vector3(-0.2f, 0.35f, -0.2f), 0.3f);
        if (Juice.Instance != null) { Juice.Instance.DustRing(transform.position, 0.6f); Juice.Instance.Shake(0.25f); }
    }

    private void OnLand(float speed)
    {
        Squash(new Vector3(0.18f, -0.22f, 0.18f), 0.22f);
        if (runDust != null) runDust.Emit(8);   // puff when landing
        if (speed > 4f) AudioManager.Play(AudioManager.Sound.Land, 0.08f);
        // a hard landing kicks up a ring of dust and shakes the camera a little
        if (speed > 9f && Juice.Instance != null)
        {
            Juice.Instance.DustRing(transform.position, Mathf.InverseLerp(9f, 20f, speed));
            if (speed > 14f) Juice.Instance.Shake(0.25f);
        }
    }

    private void Squash(Vector3 punch, float duration)
    {
        model.DOKill(true);   // finish the previous squash so the scale goes back to normal
        model.DOPunchScale(punch, duration, 4, 0.5f);
    }

    /// <summary>Checkpoints call this: the player respawns here from now on.</summary>
    public void SetSpawnPoint(Vector3 point)
    {
        spawnPoint = point;
    }

    /// <summary>Falling off or touching a trap: -1 life and back to the last checkpoint.</summary>
    public void Hurt(string cause = "fell off")
    {
        if (hurtCooldown > 0f || (GameState.Instance != null && GameState.Instance.IsOver)) return;
        Debug.Log("[Player] hurt by " + cause + " at " + transform.position + " -> back to checkpoint " + spawnPoint);
        hurtCooldown = 1f;
        AudioManager.Play(AudioManager.Sound.Hurt);
        if (Juice.Instance != null) { Juice.Instance.Shake(0.7f); Juice.Instance.Sparkle(transform.position + Vector3.up * 0.6f, new Color(1f, 0.45f, 0.35f), 18, 1f); }
        bool alive = GameState.Instance == null || GameState.Instance.LoseLife();
        Respawn();
        if (!alive)
        {
            Frozen = true;   // game over: stay still until the restart
            return;
        }
        Squash(new Vector3(0.3f, -0.3f, 0.3f), 0.35f);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Standing on top of a moving platform?
        if (hit.normal.y > 0.5f)
        {
            Mover mover = hit.collider.GetComponentInParent<Mover>();
            if (mover != null) groundMover = mover;
            FallingPlatform ice = hit.collider.GetComponentInParent<FallingPlatform>();
            if (ice != null) ice.Step();
        }
    }

    /// <summary>Move the player somewhere instantly (guides use it) and put the camera behind them.</summary>
    public void TeleportTo(Vector3 position, float yaw)
    {
        Debug.Log("[Player] teleported to " + position);
        controller.enabled = false;
        transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
        controller.enabled = true;
        horizontal = Vector3.zero;
        vertical = 0f;
        groundMover = null;
        if (cam.TryGetComponent(out ThirdPersonCamera follow)) follow.Snap();
    }

    private void Respawn()
    {
        controller.enabled = false;   // CharacterController blocks teleporting while enabled
        transform.position = spawnPoint;
        controller.enabled = true;
        horizontal = Vector3.zero;
        vertical = 0f;
        groundMover = null;
    }
}
