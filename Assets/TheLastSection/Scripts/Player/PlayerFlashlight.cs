using UnityEngine;

namespace TheLastSection
{
    public sealed class PlayerFlashlight : MonoBehaviour
    {
        [SerializeField] private Transform view;
        [SerializeField] private GameObject heldModel;
        [SerializeField] private Light beam;

        public bool IsHeld { get; private set; }
        public bool IsOn => IsHeld && beam.enabled;

        private void Awake()
        {
            transform.SetParent(view, false);
        }

        public void Equip()
        {
            if (IsHeld)
                return;

            IsHeld = true;
            heldModel.SetActive(true);
            beam.enabled = true;
        }

        public void Toggle()
        {
            if (IsHeld)
                beam.enabled = !beam.enabled;
        }

        public bool Illuminates(Collider target)
        {
            if (!IsOn)
                return false;

            var origin = beam.transform.position;
            var offset = target.bounds.center - origin;
            var distance = offset.magnitude;
            if (distance <= 0.01f || distance > beam.range)
                return false;

            var direction = offset / distance;
            var cone = Mathf.Cos(beam.spotAngle * 0.5f * Mathf.Deg2Rad);
            return Vector3.Dot(beam.transform.forward, direction) >= cone &&
                Physics.Raycast(origin, direction, out var hit, distance,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
                hit.collider == target;
        }
    }
}
