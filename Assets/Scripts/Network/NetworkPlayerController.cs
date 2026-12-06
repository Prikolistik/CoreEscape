using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CoreEscape
{
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public sealed class NetworkPlayerController : NetworkBehaviour
    {
        [SerializeField] private GameObject playerCamera;
        [SerializeField, Min(0.1f)] private float walkSpeed = 3f;
        [SerializeField, Min(0.1f)] private float runSpeed = 6f;
        [SerializeField, Min(0.1f)] private float jumpSpeed = 4.7f;
        [SerializeField] private LayerMask groundLayers = 1;
        [SyncVar] private bool netMoving;
        [SyncVar] private bool netRunning;
        [SyncVar] private bool netGrounded;
        [SyncVar] private float netVerticalSpeed;

        private Rigidbody body;
        private float pitch;
        private bool jumpRequested;
        private float nextReport;

        public bool IsMoving => netMoving;
        public bool IsRunning => netRunning;
        public bool IsGrounded => netGrounded;
        public float VerticalSpeed => netVerticalSpeed;

        private void Awake() => body = GetComponent<Rigidbody>();

        public override void OnStartLocalPlayer()
        {
            body.isKinematic = false;
            playerCamera.SetActive(true);
            SetCursor(true);
        }

        public override void OnStopLocalPlayer()
        {
            playerCamera.SetActive(false);
            body.isKinematic = true;
            SetCursor(false);
        }

        private void Update()
        {
            if (!isLocalPlayer)
                return;
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                SetCursor(false);
            if (mouse != null && mouse.rightButton.wasPressedThisFrame)
                SetCursor(true);
            if (!HasControl())
                return;

            if (mouse != null)
            {
                Vector2 look = mouse.delta.ReadValue() * 0.13f;
                body.rotation = body.rotation * Quaternion.Euler(0, look.x, 0);
                pitch = Mathf.Clamp(pitch - look.y, -40f, 55f);
                playerCamera.transform.localRotation = Quaternion.Euler(pitch + 13f, 0f, 0f);
            }
            if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
                jumpRequested = true;
        }

        private void FixedUpdate()
        {
            if (!isLocalPlayer)
                return;

            var keyboard = Keyboard.current;
            Vector2 input = keyboard == null || !HasControl() ? Vector2.zero :
                new Vector2((keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0),
                    (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0));
            input = Vector2.ClampMagnitude(input, 1f);
            bool moving = input.sqrMagnitude > 0.01f;
            bool running = moving && keyboard.leftShiftKey.isPressed;
            bool grounded = Physics.SphereCast(transform.position + Vector3.up * 0.28f, 0.21f,
                Vector3.down, out _, 0.14f, groundLayers, QueryTriggerInteraction.Ignore);
            Vector3 velocity = body.rotation * new Vector3(input.x, 0f, input.y) * (running ? runSpeed : walkSpeed);
            velocity.y = jumpRequested && grounded ? jumpSpeed : body.linearVelocity.y;
            body.linearVelocity = velocity;
            if (jumpRequested && grounded)
                grounded = false;
            jumpRequested = false;

            if (Time.time >= nextReport)
            {
                nextReport = Time.time + 0.08f;
                CmdReportState(moving, running, grounded, velocity.y);
            }
        }

        [Command(channel = Channels.Unreliable)]
        private void CmdReportState(bool moving, bool running, bool grounded, float verticalSpeed)
        {
            if (float.IsNaN(verticalSpeed) || float.IsInfinity(verticalSpeed))
                return;
            netMoving = moving;
            netRunning = moving && running;
            netGrounded = grounded;
            netVerticalSpeed = Mathf.Clamp(verticalSpeed, -30f, 15f);
        }

        private static void SetCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        private static bool HasControl()
        {
#if CORE_ESCAPE_MIRROR_CHECK
            // Два проверочных процесса получают тестовый ввод и работают в фоновом режиме.
            if (MirrorProcessCheck.Active)
                return true;
#endif
            return Cursor.lockState == CursorLockMode.Locked;
        }
    }
}
