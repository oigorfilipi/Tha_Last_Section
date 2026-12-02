using UnityEngine;

namespace TheLastSection
{
    public sealed class PlayerFlashlight : MonoBehaviour
    {
        [SerializeField] private InventoryItem item;
        [SerializeField] private GameObject heldModel;
        [SerializeField] private GameObject freeRightHand;
        [SerializeField] private Light beam;

        private PlayerInventory inventory;
        private PlayerRaycast playerRaycast;
        private LiaGestures gestures;
        private bool wasHeld;

        public bool IsOwned => inventory.Contains(item);
        public bool IsHeld => item != null && inventory.SelectedItem == item;
        public bool IsOn => IsHeld && beam.enabled;

        private void Awake()
        {
            inventory = GetComponentInParent<PlayerInventory>();
            playerRaycast = new PlayerRaycast(inventory.transform);
            gestures = GetComponentInParent<LiaGestures>();
        }

        private void OnEnable()
        {
            inventory.Changed += RefreshEquipment;
            wasHeld = IsHeld;
            beam.enabled = wasHeld;
            SyncHeldModel();
        }

        private void OnDisable()
        {
            inventory.Changed -= RefreshEquipment;
            ShowHeldModel(false);
            beam.enabled = false;
        }

        public bool TryCollect() => inventory.TryCollect(item);

        private void RefreshEquipment()
        {
            var held = IsHeld;
            if (wasHeld == held)
                return;

            wasHeld = held;
            beam.enabled = held;
            if (held)
            {
                ShowHeldModel(true);
                gestures?.EquipFlashlight();
            }
            else if (gestures == null || !gestures.TryStoreFlashlight())
                ShowHeldModel(false);
        }

        internal void SyncHeldModel() => ShowHeldModel(isActiveAndEnabled && IsHeld);

        private void ShowHeldModel(bool held)
        {
            heldModel.SetActive(held);
            if (freeRightHand != null)
                freeRightHand.SetActive(!held);
        }

        public void Toggle()
        {
            if (!IsHeld)
                return;

            beam.enabled = !beam.enabled;
            gestures?.ToggleFlashlight();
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
