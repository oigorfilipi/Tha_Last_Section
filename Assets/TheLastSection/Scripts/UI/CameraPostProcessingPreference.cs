using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UniversalAdditionalCameraData))]
    public sealed class CameraPostProcessingPreference : MonoBehaviour
    {
        private UniversalAdditionalCameraData cameraData;

        private void Awake()
        {
            cameraData = GetComponent<UniversalAdditionalCameraData>();
        }

        private void OnEnable()
        {
            GameGraphicsSettings.PostProcessingChanged += Apply;
            Apply(GameGraphicsSettings.PostProcessingEnabled);
        }

        private void OnDisable()
        {
            GameGraphicsSettings.PostProcessingChanged -= Apply;
        }

        private void Apply(bool enabled)
        {
            cameraData.renderPostProcessing = enabled;
        }
    }
}
