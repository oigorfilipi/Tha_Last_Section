using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CinemaProjector))]
    public sealed class EraAmbience : MonoBehaviour
    {
        [SerializeField] private AudioSource presentSource;
        [SerializeField] private AudioSource pastSource;
        [SerializeField, Min(0f)] private float crossfadeSeconds = 0.85f;

        private CinemaProjector projector;
        private float presentLevel;
        private float pastLevel;
        private float pastBlend;
        private float targetBlend;
        private bool started;

        private void Awake()
        {
            projector = GetComponent<CinemaProjector>();
            presentLevel = presentSource.volume;
            pastLevel = pastSource.volume;
        }

        private void OnEnable()
        {
            projector.EraChanged += SetTarget;
            if (started)
                StartLoops();
        }

        private void Start()
        {
            started = true;
            StartLoops();
        }

        private void OnDisable()
        {
            projector.EraChanged -= SetTarget;
            if (!started)
                return;

            presentSource.Stop();
            pastSource.Stop();
        }

        private void StartLoops()
        {
            SetTarget(projector.CurrentEra);
            pastBlend = targetBlend;
            ApplyBlend();
            presentSource.Play();
            pastSource.Play();
        }

        private void SetTarget(CinemaEra era)
        {
            targetBlend = era == CinemaEra.Past ? 1f : 0f;
        }

        private void Update()
        {
            if (pastBlend == targetBlend || PauseMenu.IsPaused)
                return;

            pastBlend = crossfadeSeconds > 0f
                ? Mathf.MoveTowards(pastBlend, targetBlend, Time.deltaTime / crossfadeSeconds)
                : targetBlend;
            ApplyBlend();
        }

        private void ApplyBlend()
        {
            const float halfPi = Mathf.PI * 0.5f;
            presentSource.volume = presentLevel * Mathf.Sin((1f - pastBlend) * halfPi);
            pastSource.volume = pastLevel * Mathf.Sin(pastBlend * halfPi);
        }
    }
}
