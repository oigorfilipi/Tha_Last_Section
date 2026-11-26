using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
    public sealed class CartResetStation : CinemaInteractable
    {
        private const float MinimumDisplacement = 0.15f;
        private const float FeedbackSeconds = 2f;
        [SerializeField] private CinemaRun run;
        [SerializeField] private BoxCollider cartCollider;

        private readonly Collider[] overlaps = new Collider[16];
        private Rigidbody cart;
        private Vector3 initialPosition;
        private Quaternion initialRotation;
        private Vector3 initialBoxCenter;
        private Vector3 boxHalfSize;
        private float blockedUntil;

        private bool CanReset => run.Result == RunResult.Playing && !run.HasStartedCountdown &&
            (cart.position - initialPosition).sqrMagnitude >= MinimumDisplacement * MinimumDisplacement;

        public override string Prompt => !CanReset ? string.Empty :
            Time.unscaledTime < blockedUntil ? "Afaste-se da posição inicial do carrinho" : "[E] Repor carrinho";

        private void Awake()
        {
            cart = GetComponent<Rigidbody>();
            initialPosition = cart.position;
            initialRotation = cart.rotation;
            initialBoxCenter = transform.TransformPoint(cartCollider.center);
            var scale = transform.lossyScale;
            boxHalfSize = Vector3.Scale(cartCollider.size, new Vector3(
                Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z))) * 0.5f;
        }

        public override void Interact() => InteractWithGesture();

        internal override LiaGesture? InteractWithGesture()
        {
            if (!CanReset)
                return null;

            if (IsInitialSpaceOccupied())
            {
                blockedUntil = Time.unscaledTime + FeedbackSeconds;
                return null;
            }

            cart.position = initialPosition;
            cart.rotation = initialRotation;
            cart.linearVelocity = Vector3.zero;
            cart.angularVelocity = Vector3.zero;
            cart.WakeUp();
            blockedUntil = 0f;
            return LiaGesture.Reach;
        }

        private bool IsInitialSpaceOccupied()
        {
            var count = Physics.OverlapBoxNonAlloc(initialBoxCenter, boxHalfSize, overlaps,
                initialRotation, Physics.AllLayers, QueryTriggerInteraction.Ignore);
            for (var index = 0; index < count; index++)
            {
                var hit = overlaps[index];
                if (hit.attachedRigidbody != cart &&
                    !Physics.GetIgnoreLayerCollision(cartCollider.gameObject.layer, hit.gameObject.layer) &&
                    !Physics.GetIgnoreCollision(cartCollider, hit))
                    return true;
            }

            return count == overlaps.Length;
        }
    }
}
