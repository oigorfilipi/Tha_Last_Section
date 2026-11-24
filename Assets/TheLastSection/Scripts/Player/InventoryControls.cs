using UnityEngine;
using UnityEngine.InputSystem;

namespace TheLastSection
{
    [RequireComponent(typeof(PlayerInput), typeof(PlayerInventory), typeof(FirstPersonController))]
    public sealed class InventoryControls : MonoBehaviour
    {
        [SerializeField] private PlayerFlashlight flashlight;

        private readonly InputAction[] slotActions = new InputAction[PlayerInventory.SlotCount];
        private FirstPersonController movement;
        private PlayerInventory inventory;
        private InputAction emptyHands;
        private InputAction toggleFlashlight;

        private void Start()
        {
            movement = GetComponent<FirstPersonController>();
            inventory = GetComponent<PlayerInventory>();
            var actions = GetComponent<PlayerInput>().actions;
            for (var slot = 0; slot < slotActions.Length; slot++)
                slotActions[slot] = actions.FindAction($"Player/Slot{slot + 1}", true);
            emptyHands = actions.FindAction("Player/EmptyHands", true);
            toggleFlashlight = actions.FindAction("Player/ToggleFlashlight", true);
        }

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput || !movement.isActiveAndEnabled || Cursor.lockState != CursorLockMode.Locked)
                return;

            if (emptyHands.WasPressedThisFrame())
                inventory.SelectSlot(PlayerInventory.EmptyHands);
            else
            {
                for (var slot = 0; slot < slotActions.Length; slot++)
                {
                    if (!slotActions[slot].WasPressedThisFrame())
                        continue;
                    inventory.SelectSlot(inventory.SelectedSlot == slot ? PlayerInventory.EmptyHands : slot);
                    break;
                }
            }

            if (toggleFlashlight.WasPressedThisFrame())
                flashlight.Toggle();
        }
    }
}
