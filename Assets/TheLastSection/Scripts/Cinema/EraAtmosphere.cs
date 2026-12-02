using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    public sealed class EraAtmosphere : MonoBehaviour
    {
        private static readonly int Switch = Animator.StringToHash("Trocar");

        [SerializeField] private GameObject present;
        [SerializeField] private GameObject past;
        [SerializeField] private Animator relay;
        [SerializeField] private ParticleSystem[] particles;
        [SerializeField] private Light equipmentLamp;
        [SerializeField] private GameObject equipmentReady;
        [SerializeField, Min(0f)] private float equipmentIdle = .08f;
        [SerializeField, Min(0f)] private float equipmentOn = 1.25f;
        [SerializeField] private Light[] backgroundLamps = System.Array.Empty<Light>();
        [SerializeField, Range(.20f, 1f)] private float pastFill = .60f;

        private CinemaProjector projector;
        private int[] authoredLimits;
        private float[] authoredFill;
        private int quality = -1;

        private void Awake()
        {
            projector = FindAnyObjectByType<CinemaProjector>();
            authoredLimits = new int[particles.Length];
            for (int index = 0; index < particles.Length; index++)
                authoredLimits[index] = particles[index].main.maxParticles;
            authoredFill = new float[backgroundLamps.Length];
            for (int index = 0; index < backgroundLamps.Length; index++)
                if (backgroundLamps[index] != null)
                    authoredFill[index] = backgroundLamps[index].intensity;
        }

        private void OnEnable()
        {
            if (projector != null)
                projector.EraChanged += OnEraChanged;
            GameGraphicsSettings.PostProcessingChanged += SetParticleVisibility;
            if (didStart)
                Synchronize();
        }

        private void Start() => Synchronize();

        private void OnDisable()
        {
            if (projector != null)
                projector.EraChanged -= OnEraChanged;
            GameGraphicsSettings.PostProcessingChanged -= SetParticleVisibility;
            ApplyFill(1f);
        }

        private void Synchronize()
        {
            if (projector != null)
                ShowEra(projector.CurrentEra);
            UpdateParticleBudget();
            SetParticleVisibility(GameGraphicsSettings.PostProcessingEnabled);
            if (equipmentLamp != null)
                equipmentLamp.intensity = EquipmentTarget;
        }

        private void OnEraChanged(CinemaEra era)
        {
            ShowEra(era);
            relay.SetTrigger(Switch);
        }

        private void ShowEra(CinemaEra era)
        {
            present.SetActive(era == CinemaEra.Present);
            past.SetActive(era == CinemaEra.Past);
            ApplyFill(era == CinemaEra.Past ? pastFill : 1f);
        }

        private void ApplyFill(float multiplier)
        {
            for (int index = 0; index < backgroundLamps.Length; index++)
            {
                var lamp = backgroundLamps[index];
                if (lamp != null)
                    lamp.intensity = authoredFill[index] * multiplier;
            }
        }

        private void LateUpdate()
        {
            if (quality != QualitySettings.GetQualityLevel())
                UpdateParticleBudget();

            if (equipmentLamp != null && equipmentLamp.intensity != EquipmentTarget)
                equipmentLamp.intensity = Mathf.MoveTowards(equipmentLamp.intensity, EquipmentTarget, Time.deltaTime * 4f);
        }

        private float EquipmentTarget => equipmentReady != null && equipmentReady.activeInHierarchy
            ? equipmentOn
            : equipmentIdle;

        private void UpdateParticleBudget()
        {
            quality = QualitySettings.GetQualityLevel();
            var reduced = GameGraphicsSettings.UsesReducedQuality;
            for (int index = 0; index < particles.Length; index++)
            {
                var main = particles[index].main;
                main.maxParticles = reduced ? Mathf.Max(1, authoredLimits[index] / 2) : authoredLimits[index];
            }
        }

        private void SetParticleVisibility(bool visible)
        {
            foreach (var system in particles)
                system.gameObject.SetActive(visible);
        }
    }
}
