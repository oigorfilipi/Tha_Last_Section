using UnityEngine;

namespace TheLastSection
{
    internal static class EraCollisionCheck
    {
        private const float ContactTolerance = 0.005f;

        internal static bool HasSpace(CharacterController player, GameObject destination)
        {
            var playerTransform = player.transform;
            var scale = playerTransform.lossyScale;
            var radius = player.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
            var axisLength = Mathf.Max(0f, player.height * Mathf.Abs(scale.y) * 0.5f - radius);
            var center = playerTransform.TransformPoint(player.center);
            var axis = playerTransform.up * axisLength;

            foreach (var box in destination.GetComponentsInChildren<BoxCollider>(true))
            {
                if (!box.enabled || box.isTrigger || !IsActiveInEra(box.transform, destination.transform) ||
                    Physics.GetIgnoreLayerCollision(player.gameObject.layer, box.gameObject.layer))
                    continue;

                var boxTransform = box.transform;
                var boxCenter = boxTransform.TransformPoint(box.center);
                var toBoxSpace = Quaternion.Inverse(boxTransform.rotation);
                var boxScale = boxTransform.lossyScale;
                var halfSize = Vector3.Scale(box.size, new Vector3(Mathf.Abs(boxScale.x),
                    Mathf.Abs(boxScale.y), Mathf.Abs(boxScale.z))) * 0.5f;
                var lower = toBoxSpace * (center - axis - boxCenter);
                var upper = toBoxSpace * (center + axis - boxCenter);
                if (OverlapsBox(lower, upper, radius, halfSize))
                    return false;
            }

            return true;
        }

        private static bool IsActiveInEra(Transform child, Transform era)
        {
            // The era root itself is inactive until the change is approved.
            for (var item = child; item != era; item = item.parent)
            {
                if (!item.gameObject.activeSelf)
                    return false;
            }

            return true;
        }

        // In box space, find the point on the capsule axis closest to the box.
        internal static bool OverlapsBox(Vector3 lower, Vector3 upper, float radius, Vector3 halfSize)
        {
            var segment = upper - lower;
            var min = 0f;
            var max = 1f;
            for (var i = 0; i < 16; i++)
            {
                var t = (min + max) * 0.5f;
                var offset = OffsetFromBox(lower + segment * t, halfSize);
                if (Vector3.Dot(offset, segment) > 0f)
                    max = t;
                else
                    min = t;
            }

            var clearance = OffsetFromBox(lower + segment * ((min + max) * 0.5f), halfSize);
            var contactRadius = Mathf.Max(0f, radius - ContactTolerance);
            return clearance.sqrMagnitude < contactRadius * contactRadius;
        }

        private static Vector3 OffsetFromBox(Vector3 point, Vector3 halfSize) => new Vector3(
            point.x - Mathf.Clamp(point.x, -halfSize.x, halfSize.x),
            point.y - Mathf.Clamp(point.y, -halfSize.y, halfSize.y),
            point.z - Mathf.Clamp(point.z, -halfSize.z, halfSize.z));
    }
}
