using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(20)]
    [RequireComponent(typeof(FirstPersonController), typeof(CharacterController))]
    public sealed class LiaLocomotion : MonoBehaviour
    {
        private static readonly int Speed = Animator.StringToHash("Velocidade");
        private static readonly int Crouched = Animator.StringToHash("Agachada");
        private static readonly int Grounded = Animator.StringToHash("NoChao");

        [SerializeField] private Animator body;
        [SerializeField] private Animator hands;

        private FirstPersonController movement;
        private CharacterController capsule;
        private Quaternion bodyRestRotation;

        private void Awake()
        {
            movement = GetComponent<FirstPersonController>();
            capsule = GetComponent<CharacterController>();
            bodyRestRotation = body.transform.localRotation;
        }

        private void Update()
        {
            if (PauseMenu.BlocksOptionalInput)
                return;

            var hasMovement = movement.isActiveAndEnabled;
            var velocity = hasMovement ? Vector3.ProjectOnPlane(capsule.velocity, transform.up) : Vector3.zero;
            var speed = velocity.magnitude;
            var grounded = !hasMovement || capsule.isGrounded;
            Apply(body, speed, movement.IsCrouching, grounded);
            Apply(hands, speed, movement.IsCrouching, grounded);

            if (grounded && speed > .12f)
            {
                var direction = transform.InverseTransformDirection(velocity);
                var yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
                var facing = Quaternion.AngleAxis(yaw, Vector3.up) * bodyRestRotation;
                body.transform.localRotation = Quaternion.RotateTowards(body.transform.localRotation, facing, 720f * Time.deltaTime);
            }
        }

        internal void FaceForward() => body.transform.localRotation = bodyRestRotation;

        private static void Apply(Animator animator, float speed, bool crouched, bool grounded)
        {
            animator.SetFloat(Speed, speed, speed < .12f ? .045f : .105f, Time.deltaTime);
            animator.SetBool(Crouched, crouched);
            animator.SetBool(Grounded, grounded);
        }
    }
}
