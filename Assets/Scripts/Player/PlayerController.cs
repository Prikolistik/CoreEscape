using UnityEngine;
using UnityEngine.InputSystem;

namespace CoreEscape
{
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider), typeof(Health))]
    public sealed class PlayerController : Actor
    {
        [SerializeField] private Transform eyes;
        [SerializeField, Min(0.01f)] private float sensitivity = 0.13f;
        private Rigidbody body;
        private Vector2 movement;
        private float yaw;
        private float pitch;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            yaw = transform.eulerAngles.y;
        }

        private void Update()
        {
            if (Time.timeScale == 0f)
            {
                movement = Vector2.zero;
                return;
            }

            var keyboard = Keyboard.current;
            movement = keyboard == null ? Vector2.zero : new Vector2(
                (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0),
                (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0));
            movement = Vector2.ClampMagnitude(movement, 1f);

            if (Mouse.current == null)
                return;

            Vector2 look = Mouse.current.delta.ReadValue() * sensitivity;
            yaw += look.x;
            pitch = Mathf.Clamp(pitch - look.y, -85f, 85f);
            eyes.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void FixedUpdate()
        {
            var heading = Quaternion.Euler(0f, yaw, 0f);
            body.MoveRotation(heading);
            Vector3 velocity = heading * new Vector3(movement.x, 0f, movement.y) * Speed;
            velocity.y = body.linearVelocity.y;
            body.linearVelocity = velocity;
        }
    }
}
