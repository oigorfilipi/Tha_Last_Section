using System;
using UnityEngine;

namespace TheLastSection
{
    public sealed class PlayerInventory : MonoBehaviour
    {
        internal const string SaveKey = "TheLastSection.Inventory";
        public const int SlotCount = 5;
        public const int EmptyHands = -1;
        private const int FlashlightSlot = 0;

        [SerializeField] private InventoryItem flashlight;
        [SerializeField] private bool flashlightAvailable = true;
        [SerializeField] private InventoryItem[] otherItems = Array.Empty<InventoryItem>();

        private readonly InventoryItem[] slots = new InventoryItem[SlotCount];

        public event Action Changed;
        internal event Action Collected;
        public int SelectedSlot { get; private set; } = EmptyHands;
        public InventoryItem SelectedItem => GetItem(SelectedSlot);

        private void Awake()
        {
            var saved = PlayerPrefs.GetString(SaveKey).Split('|');
            for (var slot = 0; slot < SlotCount && slot + 1 < saved.Length; slot++)
            {
                var item = ResolveItem(saved[slot + 1]);
                if (item != null && (slot == FlashlightSlot) == (item == flashlight) && Array.IndexOf(slots, item) < 0)
                    slots[slot] = item;
            }

            // A corridor record from older versions proves that the tool was collected.
            if (slots[FlashlightSlot] == null && CorridorProgress.HasRecord)
                slots[FlashlightSlot] = flashlight;
        }

        public InventoryItem GetItem(int slot)
        {
            if (slot < 0 || slot >= SlotCount || (slot == FlashlightSlot && !flashlightAvailable))
                return null;
            return slots[slot];
        }

        public bool Contains(InventoryItem item) =>
            item != null && GetItem(Array.IndexOf(slots, item)) == item;

        public bool TryCollect(InventoryItem item)
        {
            if (item == null || (item == flashlight && !flashlightAvailable) ||
                ResolveItem(item.Id) != item || Contains(item))
                return false;

            // Keep the essential tool available even when every general-purpose slot is occupied.
            var slot = item == flashlight ? FlashlightSlot : Array.IndexOf(slots, null, FlashlightSlot + 1);
            if (slot < 0)
                return false;

            slots[slot] = item;
            SelectedSlot = slot;
            Save();
            Changed?.Invoke();
            Collected?.Invoke();
            return true;
        }

        public void SelectSlot(int slot)
        {
            var selection = GetItem(slot) == null ? EmptyHands : slot;
            if (SelectedSlot == selection)
                return;

            SelectedSlot = selection;
            Changed?.Invoke();
        }

        private InventoryItem ResolveItem(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || id.Contains('|'))
                return null;
            if (flashlight != null && flashlight.Id == id)
                return flashlight;

            foreach (var item in otherItems)
                if (item != null && item.Id == id)
                    return item;
            return null;
        }

        private void Save()
        {
            var values = new string[SlotCount + 1];
            // Keep the v1.88 save layout. Equipment selection lasts only for the current scene.
            values[0] = EmptyHands.ToString();
            for (var slot = 0; slot < SlotCount; slot++)
                values[slot + 1] = slots[slot]?.Id;
            PlayerPrefs.SetString(SaveKey, string.Join("|", values));
            PlayerPrefs.Save();
        }
    }
}
