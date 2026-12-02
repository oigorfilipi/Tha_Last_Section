using System;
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
        private PushRigidbody pushRigidbody;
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
        private bool hasTouchedGround;
        private float groundNormalY;

        public event Action Jumped;
        public event Action<float> Landed;

        public float GroundDistance { get; private set; }
        internal Collider GroundCollider { get; private set; }
        internal Vector3 GroundContact { get; private set; }
        public bool IsSprinting { get; private set; }
        public bool IsCrouching => isCrouching;

        private void Start()
        {
            controller = GetComponent<CharacterController>();
            pushRigidbody = GetComponent<PushRigidbody>();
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
            if (PauseMenu.BlocksGameplayInput)
            {
                GroundDistance = 0f;
                GroundCollider = null;
                return;
            }

            if (Mouse.current?.leftButton.wasPressedThisFrame == true)
                SetCursorLocked(true);

            var hasControl = Cursor.lockState == CursorLockMode.Locked;
            if (hasControl)
                LookAround();

            var input = hasControl ? Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f) : Vector2.zero;
            MovePlayer(input, hasControl && sprint.IsPressed(), hasControl && crouch.IsPressed(),
                hasControl && jump.WasPressedThisFrame(), Time.deltaTime);
        }

        private void MovePlayer(Vector2 input, bool wantsSprint, bool wantsCrouch, bool wantsJump, float deltaTime)
        {
            GroundDistance = 0f;
            GroundCollider = null;
            UpdateStance(wantsCrouch, deltaTime);
            IsSprinting = wantsSprint && !isCrouching;
            var speed = IsSprinting ? sprintSpeed : isCrouching ? crouchSpeed : walkSpeed;

            var horizontal = (transform.right * input.x + transform.forward * input.y) * speed;
            var wasGrounded = controller.isGrounded;
            var canJumpFromGround = wasGrounded && verticalSpeed <= 0f;
            var jumped = canJumpFromGround && !isCrouching && wantsJump;
            if (canJumpFromGround)
                verticalSpeed = jumped ? Mathf.Sqrt(2f * gravity * jumpHeight) : -2f;

            var canCountSteps = wasGrounded && verticalSpeed <= 0f && input.sqrMagnitude > 0f;
            verticalSpeed -= gravity * deltaTime;
            pushRigidbody?.BeginMove(horizontal);
            groundNormalY = 0.5f;
            var collisions = controller.Move((horizontal + Vector3.up * verticalSpeed) * deltaTime);
            if ((collisions & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
                verticalSpeed = 0f;

            var isGrounded = (collisions & CollisionFlags.Below) != 0;
            if (!isGrounded)
                GroundCollider = null;
            if (jumped)
                Jumped?.Invoke();
            if (!wasGrounded && isGrounded && hasTouchedGround && verticalSpeed < 0f)
                Landed?.Invoke(-verticalSpeed);
            hasTouchedGround |= wasGrounded || isGrounded;

            if (canCountSteps && isGrounded)
            {
                var velocity = controller.velocity;
                var horizontalSpeed = new Vector2(velocity.x, velocity.z).magnitude;
                GroundDistance = horizontalSpeed * deltaTime;
            }
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (hit.normal.y <= groundNormalY)
                return;

            groundNormalY = hit.normal.y;
            GroundCollider = hit.collider;
            GroundContact = hit.point;
        }

        private void UpdateStance(bool wantsCrouch, float deltaTime)
        {
            if (wantsCrouch && !isCrouching)
                SetHeight(Mathf.Clamp(crouchHeight, controller.radius * 2f, standingHeight), true);
            else if (!wantsCrouch && isCrouching && HasHeadroom())
                SetHeight(standingHeight, false);

            var targetView = standingView - Vector3.up * (standingHeight - controller.height);
            var viewPosition = Vector3.MoveTowards(viewPivot.localPosition, targetView,
                stanceViewSpeed * deltaTime);
            if (isCrouching)
                viewPosition.y = Mathf.Min(viewPosition.y, controller.center.y + controller.height * 0.5f - controller.skinWidth);
            viewPivot.localPosition = viewPosition;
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
            var scale = transform.lossyScale;
            var worldRadius = Mathf.Max(0.01f, radius - controller.skinWidth) * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
            // Leave room at the sides while checking the full standing height.
            var standingTop = transform.TransformPoint(standingCenter + Vector3.up * (standingHeight * 0.5f));
            var upper = standingTop - transform.up * worldRadius;
            var count = Physics.OverlapCapsuleNonAlloc(lower, upper, worldRadius, headroomHits,
                Physics.AllLayers, QueryTriggerInteraction.Ignore);

            for (var i = 0; i < count; i++)
            {
                var hit = headroomHits[i];
                if (hit == controller || hit.transform.IsChildOf(transform) ||
                    Physics.GetIgnoreLayerCollision(gameObject.layer, hit.gameObject.layer) ||
                    Physics.GetIgnoreCollision(controller, hit))
                    continue;

                return false;
            }

            return count < headroomHits.Length;
        }

        private void OnDisable()
        {
            hasTouchedGround = false;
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
