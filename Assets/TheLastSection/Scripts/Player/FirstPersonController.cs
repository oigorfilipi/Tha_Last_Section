using UnityEngine;
using UnityEngine.InputSystem;

namespace TheLastSection
{
    [RequireComponent(typeof(CharacterController), typeof(PlayerInput))]
    public sealed class FirstPersonController : MonoBehaviour
    {
        [SerializeField] private Transform viewPivot;
        [SerializeField, Min(0.1f)] private float walkSpeed = 4f;
        [SerializeField, Min(0.01f)] private float mouseSensitivity = 0.12f;
        [SerializeField, Range(20f, 89f)] private float pitchLimit = 80f;
        [SerializeField, Min(1f)] private float gravity = 20f;

        private CharacterController controller;
        private InputAction move;
        private InputAction look;
        private float pitch;
        private float verticalSpeed;

        private void Start()
        {
            controller = GetComponent<CharacterController>();
            var actions = GetComponent<PlayerInput>().actions;
            move = actions.FindAction("Player/Move", true);
            look = actions.FindAction("Player/Look", true);
            SetCursorLocked(true);
        }

        private void Update()
        {
            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
                SetCursorLocked(false);
            else if (Mouse.current?.leftButton.wasPressedThisFrame == true)
                SetCursorLocked(true);

            var hasControl = Cursor.lockState == CursorLockMode.Locked;
            if (hasControl)
                LookAround();

            var input = hasControl ? Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f) : Vector2.zero;
            var horizontal = (transform.right * input.x + transform.forward * input.y) * walkSpeed;

            if (controller.isGrounded && verticalSpeed < 0f)
                verticalSpeed = -2f;

            verticalSpeed -= gravity * Time.deltaTime;
            controller.Move((horizontal + Vector3.up * verticalSpeed) * Time.deltaTime);
        }

        private void OnDisable()
        {
            SetCursorLocked(false);
        }

        private void LookAround()
        {
            var delta = look.ReadValue<Vector2>() * mouseSensitivity;
            transform.Rotate(0f, delta.x, 0f);
            pitch = Mathf.Clamp(pitch - delta.y, -pitchLimit, pitchLimit);
            viewPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
