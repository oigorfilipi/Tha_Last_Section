using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(FirstPersonController), typeof(AudioSource))]
    public sealed class PlayerMovementAudio : MonoBehaviour
    {
        [System.Serializable]
        private struct SurfaceClips
        {
            public AudioClip[] steps;
            public AudioClip landing;
        }

        [SerializeField] private AudioClip[] clips = System.Array.Empty<AudioClip>();
        [SerializeField, Min(0.1f)] private float walkStepDistance = 1.72f;
        [SerializeField, Min(0.1f)] private float sprintStepDistance = 1.96f;
        [SerializeField, Min(0.1f)] private float crouchStepDistance = 1.24f;
        [SerializeField, Range(0f, 1f)] private float walkGain = 0.62f;
        [SerializeField, Range(0f, 1f)] private float sprintGain = 0.90f;
        [SerializeField, Range(0f, 1f)] private float crouchGain = 0.33f;

        [Header("Superfícies")]
        [SerializeField] private SurfaceClips wood;
        [SerializeField] private SurfaceClips carpet;
        [SerializeField] private SurfaceClips metal;

        [Header("Salto e aterrissagem")]
        [SerializeField] private AudioClip jumpClip;
        [SerializeField] private AudioClip landingClip;
        [SerializeField, Range(0f, 1f)] private float jumpGain = 0.56f;
        [SerializeField, Range(0f, 1f)] private float landingGain = 0.92f;
        [SerializeField, Min(0.1f)] private float minimumLandingSpeed = 4f;
        [SerializeField, Min(0.1f)] private float fullLandingSpeed = 8f;

        private FirstPersonController movement;
        private AudioSource source;
        private float stepProgress = 0.5f;
        private int lastClip = -1;

        private void Awake()
        {
            movement = GetComponent<FirstPersonController>();
            source = GetComponent<AudioSource>();
        }

        private void OnEnable()
        {
            movement.Jumped += PlayJump;
            movement.Landed += PlayLanding;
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
            var steps = SurfaceAudio().steps;
            if (steps == null || steps.Length == 0)
                steps = clips;
            if (steps.Length == 0)
                return;

            lastClip = (lastClip + 1) % steps.Length;
            var clip = steps[lastClip];
            if (clip == null && clips.Length > 0)
                clip = clips[lastClip % clips.Length];
            if (clip != null)
                source.PlayOneShot(clip, gain);
        }

        private SurfaceClips SurfaceAudio() => FootstepSurface.Resolve(movement.GroundCollider, movement.GroundContact) switch
        {
            FootstepMaterial.Wood => wood,
            FootstepMaterial.Carpet => carpet,
            FootstepMaterial.Metal => metal,
            _ => default
        };

        private void PlayJump()
        {
            if (jumpClip != null)
                source.PlayOneShot(jumpClip, jumpGain);
        }

        private void PlayLanding(float speed)
        {
            if (speed < minimumLandingSpeed)
                return;

            var clip = SurfaceAudio().landing;
            if (clip == null)
                clip = landingClip;
            if (clip != null)
            {
                var impact = Mathf.Clamp01(speed / Mathf.Max(minimumLandingSpeed, fullLandingSpeed));
                source.PlayOneShot(clip, landingGain * impact);
            }
        }

        private void OnDisable()
        {
            movement.Jumped -= PlayJump;
            movement.Landed -= PlayLanding;
            stepProgress = 0.5f;
            source.Stop();
        }
    }
}
