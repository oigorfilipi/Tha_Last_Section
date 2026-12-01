using UnityEngine;
using UnityEngine.UI;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Light))]
    public sealed class ProjectionLight : MonoBehaviour
    {
        [SerializeField] private RawImage screen;
        [SerializeField] private CanvasGroup screenOpacity;
        [SerializeField, Min(0f)] private float idleIntensity = 0.25f;

        private Light lamp;
        private float projectionIntensity;

        private void Awake()
        {
            lamp = GetComponent<Light>();
            projectionIntensity = lamp.intensity;
        }

        private void OnEnable() => UpdateIntensity();

        private void LateUpdate() => UpdateIntensity();

        private void OnDisable() => lamp.intensity = projectionIntensity;

        private void UpdateIntensity()
        {
            var opacity = screen.isActiveAndEnabled ? screenOpacity.alpha : 0f;
            var intensity = Mathf.Lerp(idleIntensity, projectionIntensity, opacity);
            if (lamp.intensity != intensity)
                lamp.intensity = intensity;
        }
    }
}
