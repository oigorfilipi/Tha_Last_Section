using UnityEngine;
using UnityEngine.InputSystem;

namespace TheLastSection
{
    [RequireComponent(typeof(PlayerInput))]
    public sealed class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField, Min(0.1f)] private float interactionDistance = 3f;
        [SerializeField] private Collider extraInteractionArea;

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
            var ray = new Ray(view.position, view.forward);
            var hitSolid = Physics.Raycast(ray, out var hit, interactionDistance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            var target = hitSolid ? hit.collider.GetComponentInParent<CinemaInteractable>() : null;
            target = GetExtraTarget(ray, hitSolid ? hit.distance : interactionDistance) ?? target;
            if (target == null)
                return;

            Prompt = target.Prompt;
            if (interact.WasPressedThisFrame())
                target.Interact();
        }

        private CinemaInteractable GetExtraTarget(Ray ray, float maxDistance)
        {
            if (extraInteractionArea == null || !extraInteractionArea.enabled ||
                !extraInteractionArea.gameObject.activeInHierarchy ||
                !extraInteractionArea.Raycast(ray, out _, maxDistance))
                return null;

            var target = extraInteractionArea.GetComponentInParent<CinemaInteractable>();
            return target != null && !string.IsNullOrEmpty(target.Prompt) ? target : null;
        }
    }
}
