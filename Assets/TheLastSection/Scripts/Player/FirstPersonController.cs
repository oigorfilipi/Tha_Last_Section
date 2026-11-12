using UnityEngine;
using UnityEngine.InputSystem;

namespace TheLastSection
{
    [RequireComponent(typeof(CharacterController), typeof(PlayerInput))]
    public sealed class FirstPersonController : MonoBehaviour
    {
        [SerializeField] private Transform viewPivot;
        [SerializeField, Min(0.1f)] private float walkSpeed = 4f;
        [SerializeField, Min(0.1f)] private float sprintSpeed = 6.8f;
        [SerializeField, Min(0.1f)] private float crouchSpeed = 2f;
        [SerializeField, Min(0.1f)] private float crouchHeight = 1.06f;
        [SerializeField, Min(0.1f)] private float stanceViewSpeed = 7f;
        [SerializeField, Min(0.1f)] private float jumpHeight = 0.85f;
        [SerializeField, Min(0.01f)] private float mouseSensitivity = 0.12f;
        [SerializeField, Range(20f, 89f)] private float pitchLimit = 80f;
        [SerializeField, Min(1f)] private float gravity = 20f;

        private readonly Collider[] headroomHits = new Collider[16];
        private CharacterController controller;
        private InputAction move;
        private InputAction look;
        private InputAction sprint;
        private InputAction jump;
        private InputAction crouch;
        private Vector3 standingCenter;
        private Vector3 standingView;
        private float standingHeight;
        private float pitch;
        private float verticalSpeed;
        private bool isCrouching;

        private void Start()
        {
            controller = GetComponent<CharacterController>();
            standingHeight = controller.height;
            standingCenter = controller.center;
            standingView = viewPivot.localPosition;

            var actions = GetComponent<PlayerInput>().actions;
            move = actions.FindAction("Player/Move", true);
            look = actions.FindAction("Player/Look", true);
            sprint = actions.FindAction("Player/Sprint", true);
            jump = actions.FindAction("Player/Jump", true);
            crouch = actions.FindAction("Player/Crouch", true);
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

            UpdateStance(hasControl && crouch.IsPressed());
            var input = hasControl ? Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f) : Vector2.zero;
            var speed = isCrouching ? crouchSpeed : walkSpeed;
            if (hasControl && !isCrouching && sprint.IsPressed())
                speed = sprintSpeed;

            var horizontal = (transform.right * input.x + transform.forward * input.y) * speed;
            if (controller.isGrounded && verticalSpeed <= 0f)
                verticalSpeed = hasControl && !isCrouching && jump.WasPressedThisFrame()
                    ? Mathf.Sqrt(2f * gravity * jumpHeight)
                    : -2f;

            verticalSpeed -= gravity * Time.deltaTime;
            var collisions = controller.Move((horizontal + Vector3.up * verticalSpeed) * Time.deltaTime);
            if ((collisions & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
                verticalSpeed = 0f;
        }

        private void UpdateStance(bool wantsCrouch)
        {
            if (wantsCrouch && !isCrouching)
                SetHeight(Mathf.Clamp(crouchHeight, controller.radius * 2f, standingHeight), true);
            else if (!wantsCrouch && isCrouching && HasHeadroom())
                SetHeight(standingHeight, false);

            var targetView = standingView - Vector3.up * (standingHeight - controller.height);
            viewPivot.localPosition = Vector3.MoveTowards(viewPivot.localPosition, targetView,
                stanceViewSpeed * Time.deltaTime);
        }

        private void SetHeight(float height, bool crouching)
        {
            controller.height = height;
            controller.center = standingCenter - Vector3.up * ((standingHeight - height) * 0.5f);
            isCrouching = crouching;
        }

        private bool HasHeadroom()
        {
            var radius = controller.radius;
            var lower = transform.TransformPoint(controller.center + Vector3.up * (controller.height * 0.5f - radius));
            var upper = transform.TransformPoint(standingCenter + Vector3.up * (standingHeight * 0.5f - radius));
            var scale = transform.lossyScale;
            var worldRadius = Mathf.Max(0.01f, radius - controller.skinWidth) * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
            var count = Physics.OverlapCapsuleNonAlloc(lower, upper, worldRadius, headroomHits,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

            for (var i = 0; i < count; i++)
            {
                var hit = headroomHits[i];
                if (hit != controller && !hit.transform.IsChildOf(transform))
                    return false;
            }

            return count < headroomHits.Length;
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
