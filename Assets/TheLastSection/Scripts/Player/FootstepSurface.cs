using System.Collections.Generic;
using UnityEngine;

namespace TheLastSection
{
    internal enum FootstepMaterial
    {
        Concrete,
        Wood,
        Carpet,
        Metal
    }

    [DisallowMultipleComponent]
    public sealed class FootstepSurface : MonoBehaviour
    {
        private static readonly List<FootstepSurface> overlays = new();

        [SerializeField] private FootstepMaterial material;
        [SerializeField] private bool overlay;

        private void OnEnable()
        {
            if (overlay)
                overlays.Add(this);
        }

        private void OnDisable() => overlays.Remove(this);

        internal static FootstepMaterial Resolve(Collider floor, Vector3 contact)
        {
            if (floor == null)
                return FootstepMaterial.Concrete;

            var material = floor.TryGetComponent<FootstepSurface>(out var surface)
                ? surface.material
                : FootstepMaterial.Concrete;

            // Decorative cube meshes can sit just above a shared physical floor.
            float highestOverlay = -0.02f;
            var scene = floor.gameObject.scene;
            foreach (var area in overlays)
            {
                if (area.gameObject.scene != scene)
                    continue;

                var local = area.transform.InverseTransformPoint(contact);
                if (Mathf.Abs(local.x) > 0.5f || Mathf.Abs(local.z) > 0.5f)
                    continue;

                float height = area.transform.TransformPoint(new Vector3(local.x, 0.5f, local.z)).y - contact.y;
                if (height <= highestOverlay || height > 0.10f)
                    continue;

                highestOverlay = height;
                material = area.material;
            }

            return material;
        }
    }
}
