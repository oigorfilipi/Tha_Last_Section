using System;
using UnityEngine;

namespace TheLastSection
{
    public sealed class PlayerInventory : MonoBehaviour
    {
        internal const string SaveKey = "TheLastSection.Inventory";
        public const int SlotCount = 5;
        public const int EmptyHands = -1;

        [SerializeField] private InventoryItem flashlight;
        [SerializeField] private InventoryItem[] otherItems = Array.Empty<InventoryItem>();

        private readonly InventoryItem[] slots = new InventoryItem[SlotCount];

        public event Action Changed;
        public int SelectedSlot { get; private set; } = EmptyHands;
        public InventoryItem SelectedItem => GetItem(SelectedSlot);

        private void Awake()
        {
            var saved = PlayerPrefs.GetString(SaveKey).Split('|');
            for (var slot = 0; slot < SlotCount && slot + 1 < saved.Length; slot++)
            {
                var item = ResolveItem(saved[slot + 1]);
                if (item != null && (slot == 0) == (item == flashlight) && !Contains(item))
                    slots[slot] = item;
            }

            // A corridor record from older versions proves that the tool was collected.
            if (slots[0] == null && CorridorProgress.HasRecord)
                slots[0] = flashlight;

            if (int.TryParse(saved[0], out var selected) && GetItem(selected) != null)
                SelectedSlot = selected;
        }

        public InventoryItem GetItem(int slot) => slot >= 0 && slot < SlotCount ? slots[slot] : null;

        public bool Contains(InventoryItem item) => item != null && Array.IndexOf(slots, item) >= 0;

        public bool TryCollect(InventoryItem item)
        {
            if (item == null || ResolveItem(item.Id) != item || Contains(item))
                return false;

            // Keep the essential tool available even when every general-purpose slot is occupied.
            var slot = item == flashlight ? 0 : Array.IndexOf(slots, null, 1);
            if (slot < 0)
                return false;

            slots[slot] = item;
            SelectedSlot = slot;
            Save();
            return true;
        }

        public void SelectSlot(int slot)
        {
            var selection = GetItem(slot) == null ? EmptyHands : slot;
            if (SelectedSlot == selection)
                return;

            SelectedSlot = selection;
            Save();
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
            values[0] = SelectedSlot.ToString();
            for (var slot = 0; slot < SlotCount; slot++)
                values[slot + 1] = slots[slot]?.Id;
            PlayerPrefs.SetString(SaveKey, string.Join("|", values));
            PlayerPrefs.Save();
            Changed?.Invoke();
        }
    }
}
