using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheLastSection
{
    [RequireComponent(typeof(Canvas))]
    public sealed class InventoryHud : MonoBehaviour
    {
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private TMP_Text[] labels;
        [SerializeField] private Image[] backgrounds;
        [SerializeField] private Color inactive = new Color(0.06f, 0.10f, 0.14f, 0.88f);
        [SerializeField] private Color active = new Color(0.20f, 0.39f, 0.50f, 0.96f);

        private FirstPersonController movement;
        private Canvas canvas;

        private void Awake()
        {
            movement = inventory.GetComponent<FirstPersonController>();
            canvas = GetComponent<Canvas>();
        }

        private void OnEnable()
        {
            inventory.Changed += Refresh;
            Refresh();
        }

        private void Start() => Refresh();

        private void OnDisable() => inventory.Changed -= Refresh;

        private void LateUpdate()
        {
            canvas.enabled = movement.isActiveAndEnabled && !PauseMenu.IsPaused && Cursor.lockState == CursorLockMode.Locked;
        }

        private void Refresh()
        {
            for (var slot = 0; slot < labels.Length; slot++)
            {
                var item = inventory.GetItem(slot);
                labels[slot].text = item != null ? $"{slot + 1}  {item.DisplayName}" : $"{slot + 1}  —";
                backgrounds[slot].color = inventory.SelectedSlot == slot ? active : inactive;
            }
        }
    }
}
