using UnityEngine;

namespace TheLastSection
{
    public sealed class PlayerFlashlight : MonoBehaviour
    {
        [SerializeField] private InventoryItem item;
        [SerializeField] private GameObject heldModel;
        [SerializeField] private Light beam;

        private PlayerInventory inventory;
        private PlayerRaycast playerRaycast;
        private bool wasHeld;

        public bool IsOwned => inventory.Contains(item);
        public bool IsHeld => item != null && inventory.SelectedItem == item;
        public bool IsOn => IsHeld && beam.enabled;

        private void Awake()
        {
            inventory = GetComponentInParent<PlayerInventory>();
            playerRaycast = new PlayerRaycast(inventory.transform);
        }

        private void OnEnable()
        {
            inventory.Changed += RefreshEquipment;
            ApplyEquipped(IsHeld);
        }

        private void OnDisable()
        {
            inventory.Changed -= RefreshEquipment;
            ApplyEquipped(false);
        }

        public bool TryCollect() => inventory.TryCollect(item);

        private void RefreshEquipment()
        {
            if (wasHeld != IsHeld)
                ApplyEquipped(IsHeld);
        }

        private void ApplyEquipped(bool held)
        {
            wasHeld = held;
            heldModel.SetActive(held);
            beam.enabled = held;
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
                playerRaycast.TryHit(new Ray(origin, direction), distance, out var hit) &&
                hit.collider == target;
        }
    }
}
