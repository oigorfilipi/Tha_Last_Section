using UnityEngine;
using UnityEngine.InputSystem;

namespace TheLastSection
{
    [RequireComponent(typeof(PlayerInput))]
    public sealed class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField, Min(0.1f)] private float interactionDistance = 3f;

        private InputAction interact;

        public string Prompt { get; private set; }

        private void Start()
        {
            interact = GetComponent<PlayerInput>().actions.FindAction("Player/Interact", true);
        }

        private void Update()
        {
            Prompt = null;
            if (PauseMenu.BlocksGameplayInput || Cursor.lockState != CursorLockMode.Locked)
                return;

            var view = viewCamera.transform;
            if (!Physics.Raycast(view.position, view.forward, out var hit,
                interactionDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                return;

            var target = hit.collider.GetComponentInParent<CinemaInteractable>();
            if (target == null)
                return;

            Prompt = target.Prompt;
            if (interact.WasPressedThisFrame())
                target.Interact();
        }
    }
}
