using System;
using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CinemaProjector))]
    public sealed class EraFog : MonoBehaviour
    {
        [Serializable]
        private struct FogSettings
        {
            public Color color;
            [Min(0f)] public float startDistance;
            [Min(0f)] public float endDistance;
        }

        [SerializeField] private FogSettings present = new FogSettings
        {
            color = new Color(0.15f, 0.20f, 0.28f),
            startDistance = 6f,
            endDistance = 26f
        };

        [SerializeField] private FogSettings past = new FogSettings
        {
            color = new Color(0.29f, 0.22f, 0.16f),
            startDistance = 8f,
            endDistance = 36f
        };

        private CinemaProjector projector;

        private void Awake()
        {
            projector = GetComponent<CinemaProjector>();
        }

        private void OnEnable()
        {
            projector.EraChanged += Apply;
            if (didStart)
                Apply(projector.CurrentEra);
        }

        private void Start()
        {
            Apply(projector.CurrentEra);
        }

        private void OnDisable()
        {
            projector.EraChanged -= Apply;
        }

        private void Apply(CinemaEra era)
        {
            FogSettings settings = era == CinemaEra.Past ? past : present;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = settings.color;
            RenderSettings.fogStartDistance = settings.startDistance;
            RenderSettings.fogEndDistance = Mathf.Max(settings.startDistance + 0.1f, settings.endDistance);
            RenderSettings.fog = true;
        }
    }
}
