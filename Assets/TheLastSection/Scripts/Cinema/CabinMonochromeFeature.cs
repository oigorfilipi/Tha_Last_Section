using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TheLastSection
{
    public sealed class CabinMonochromeFeature : FullScreenPassRendererFeature
    {
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            Camera camera = renderingData.cameraData.camera;
            if (camera.cameraType == CameraType.Game &&
                camera.TryGetComponent(out CabinEraCamera cabinCamera) && cabinCamera.IsPast)
            {
                base.AddRenderPasses(renderer, ref renderingData);
            }
        }
    }
}
