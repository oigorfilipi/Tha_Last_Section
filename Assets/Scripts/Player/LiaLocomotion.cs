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

            var controlled = movement.isActiveAndEnabled;
            var speed = controlled ? Vector3.ProjectOnPlane(capsule.velocity, transform.up).magnitude : 0f;
            body.SetFloat(Speed, speed, speed < .12f ? .045f : .105f, Time.deltaTime);
            body.SetBool(Crouched, movement.IsCrouching);
            body.SetBool(Grounded, !controlled || capsule.isGrounded);
        }

        internal void FaceForward() => body.transform.localRotation = bodyRestRotation;
    }
}
