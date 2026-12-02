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

        private readonly RaycastHit[] optionalHits = new RaycastHit[8];
        private InputAction interact;
        private PlayerRaycast playerRaycast;
        private LiaGestures gestures;
        private RaycastHit contact;

        public string Prompt { get; private set; }

        private void Start()
        {
            playerRaycast = new PlayerRaycast(transform);
            interact = GetComponent<PlayerInput>().actions.FindAction("Player/Interact", true);
            TryGetComponent(out gestures);
        }

        private void Update()
        {
            Prompt = null;
            if (PauseMenu.BlocksGameplayInput || Cursor.lockState != CursorLockMode.Locked)
                return;

            var view = viewCamera.transform;
            var ray = new Ray(view.position, view.forward);
            var hitSolid = playerRaycast.TryHit(ray, interactionDistance, out var hit);
            contact = hit;
            var target = hitSolid ? hit.collider.GetComponentInParent<CinemaInteractable>() : null;
            var reach = hitSolid ? hit.distance : interactionDistance;
            target = GetExtraTarget(ray, reach) ?? target ?? GetOptionalTarget(ray, reach);
            if (target == null)
                return;

            Prompt = target.Prompt;
            if (interact.WasPressedThisFrame())
                Use(target);
        }

        private void Use(CinemaInteractable target)
        {
            var hit = contact;
            contact = default;
            var touchesTarget = hit.collider != null && hit.collider.GetComponentInParent<CinemaInteractable>() == target;
            if (target.InteractWithGesture() is LiaGesture gesture)
                gestures?.Play(gesture, touchesTarget ? hit : default);
        }

        private CinemaInteractable GetOptionalTarget(Ray ray, float maxDistance)
        {
            var hits = optionalHits;
            var count = Physics.RaycastNonAlloc(ray, hits, maxDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
            if (count == hits.Length)
            {
                hits = Physics.RaycastAll(ray, maxDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
                count = hits.Length;
            }

            CinemaInteractable nearest = null;
            for (var index = 0; index < count; index++)
            {
                var hit = hits[index];
                if (hit.distance > maxDistance || !hit.collider.isTrigger ||
                    !hit.collider.TryGetComponent<OptionalTarget>(out var candidate) ||
                    candidate.Action == null || !candidate.Action.isActiveAndEnabled)
                    continue;

                nearest = candidate.Action;
                maxDistance = hit.distance;
            }
            return nearest;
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
