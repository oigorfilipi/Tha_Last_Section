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

        public bool CanInteract { get; private set; }

        private void Start()
        {
            interact = GetComponent<PlayerInput>().actions.FindAction("Player/Interact", true);
        }

        private void Update()
        {
            var view = viewCamera.transform;
            var hitSomething = Physics.Raycast(view.position, view.forward, out var hit,
                interactionDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            var projector = hitSomething ? hit.collider.GetComponentInParent<CinemaProjector>() : null;

            CanInteract = Cursor.lockState == CursorLockMode.Locked && projector != null;
            if (CanInteract && interact.WasPressedThisFrame())
                projector.SwitchEra();
        }
    }
}
