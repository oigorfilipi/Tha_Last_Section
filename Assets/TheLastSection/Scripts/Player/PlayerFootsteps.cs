using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(FirstPersonController), typeof(AudioSource))]
    public sealed class PlayerFootsteps : MonoBehaviour
    {
        [SerializeField] private AudioClip[] clips = System.Array.Empty<AudioClip>();
        [SerializeField, Min(0.1f)] private float walkStepDistance = 1.72f;
        [SerializeField, Min(0.1f)] private float sprintStepDistance = 1.96f;
        [SerializeField, Min(0.1f)] private float crouchStepDistance = 1.24f;
        [SerializeField, Range(0f, 1f)] private float walkGain = 0.62f;
        [SerializeField, Range(0f, 1f)] private float sprintGain = 0.90f;
        [SerializeField, Range(0f, 1f)] private float crouchGain = 0.33f;

        private FirstPersonController movement;
        private AudioSource source;
        private float stepProgress = 0.5f;
        private int lastClip = -1;

        private void Awake()
        {
            movement = GetComponent<FirstPersonController>();
            source = GetComponent<AudioSource>();
        }

        private void LateUpdate()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            if (!movement.isActiveAndEnabled || movement.GroundDistance <= 0f)
            {
                stepProgress = 0.5f;
                return;
            }

            var stepDistance = walkStepDistance;
            var gain = walkGain;
            if (movement.IsSprinting)
            {
                stepDistance = sprintStepDistance;
                gain = sprintGain;
            }
            else if (movement.IsCrouching)
            {
                stepDistance = crouchStepDistance;
                gain = crouchGain;
            }

            stepProgress += movement.GroundDistance / stepDistance;
            if (stepProgress < 1f)
                return;

            stepProgress %= 1f;
            if (clips.Length == 0)
                return;

            lastClip = (lastClip + 1) % clips.Length;
            var clip = clips[lastClip];
            if (clip != null)
                source.PlayOneShot(clip, gain);
        }

        private void OnDisable()
        {
            stepProgress = 0.5f;
            source.Stop();
        }
    }
}
