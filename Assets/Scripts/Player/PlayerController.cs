using UnityEngine;
using UnityEngine.InputSystem;

namespace CoreEscape
{
    [RequireComponent(typeof(CharacterController), typeof(Health))]
    public sealed class PlayerController : Actor
    {
        [SerializeField] private Camera firstPerson;
        [SerializeField] private Camera thirdPerson;
        [SerializeField] private GameObject model;
        [SerializeField, Min(0.01f)] private float sensitivity = 0.13f;
        [SerializeField, Min(1f)] private float sprintMultiplier = 1.5f;
        [SerializeField, Min(0.1f)] private float jumpHeight = 1.15f;
        [SerializeField, Min(0.1f)] private float gravity = 15f;
        [SerializeField] private Vector3 thirdPersonOffset = new Vector3(0, 0.64f, -3.1f);
        [SerializeField] private LayerMask cameraObstacles = 1;
        private CharacterController controller;
        private float verticalSpeed;
        private float pitch;
        private bool thirdPersonView;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            SetView(false);
        }

        private void Update()
        {
            if (Time.timeScale == 0f)
                return;

            Vector2 look = (Mouse.current?.delta.ReadValue() ?? Vector2.zero) * sensitivity;
            transform.Rotate(0, look.x, 0);
            pitch = Mathf.Clamp(pitch - look.y, -85f, 85f);
            firstPerson.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.tKey.wasPressedThisFrame)
                SetView(!thirdPersonView);

            Vector2 input = keyboard == null ? Vector2.zero : new Vector2(
                (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0),
                (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0));
            input = Vector2.ClampMagnitude(input, 1f);
            float speed = Speed * (keyboard != null && keyboard.leftShiftKey.isPressed ? sprintMultiplier : 1f);
            if (controller.isGrounded)
                verticalSpeed = keyboard != null && keyboard.spaceKey.wasPressedThisFrame
                    ? Mathf.Sqrt(2f * gravity * jumpHeight) : -2f;
            verticalSpeed -= gravity * Time.deltaTime;
            Vector3 motion = (transform.right * input.x + transform.forward * input.y) * speed;
            motion.y = verticalSpeed;
            if ((controller.Move(motion * Time.deltaTime) & CollisionFlags.Above) != 0 && verticalSpeed > 0)
                verticalSpeed = 0f;
        }

        private void SetView(bool external)
        {
            thirdPersonView = external;
            firstPerson.gameObject.SetActive(!external);
            thirdPerson.gameObject.SetActive(external);
            model.SetActive(external);
        }

        private void LateUpdate()
        {
            if (!thirdPersonView || Time.timeScale == 0f)
                return;

            Vector3 pivot = firstPerson.transform.position;
            Quaternion orbit = transform.rotation * Quaternion.Euler(pitch, 0, 0);
            Vector3 offset = orbit * thirdPersonOffset;
            Vector3 direction = offset.normalized;
            float distance = offset.magnitude;
            // Сфера учитывает размер ближней плоскости камеры у стены.
            if (Physics.SphereCast(pivot, 0.16f, direction, out RaycastHit hit, distance,
                    cameraObstacles, QueryTriggerInteraction.Ignore))
                distance = Mathf.Max(0f, hit.distance - 0.05f);
            // У самой стены внешний вид сохраняется, но шлем не закрывает кадр.
            model.SetActive(distance > 0.66f);
            thirdPerson.transform.SetPositionAndRotation(pivot + direction * distance, orbit);
        }
    }
}
