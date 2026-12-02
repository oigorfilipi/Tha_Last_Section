using UnityEngine;

namespace TheLastSection
{
    internal enum LiaGesture { Reach, Press, Collect }

    [DisallowMultipleComponent]
    [RequireComponent(typeof(FirstPersonController), typeof(PlayerInventory), typeof(PushRigidbody))]
    public sealed class LiaGestures : MonoBehaviour
    {
        private static readonly int Reach = Animator.StringToHash("Gestos.Alcancar");
        private static readonly int Press = Animator.StringToHash("Gestos.Pressionar");
        private static readonly int Collect = Animator.StringToHash("Gestos.Coletar");
        private static readonly int Free = Animator.StringToHash("Gestos.Livre");
        private static readonly int Pushing = Animator.StringToHash("Empurrando");

        [SerializeField] private Animator body;
        [SerializeField] private LiaContactPose hands;

        private FirstPersonController movement;
        private PlayerInventory inventory;
        private PushRigidbody push;
        private CinemaProjector projector;
        private int bodyGestures;
        private bool controlsBlocked;

        private void Awake()
        {
            movement = GetComponent<FirstPersonController>();
            inventory = GetComponent<PlayerInventory>();
            push = GetComponent<PushRigidbody>();
            bodyGestures = body.GetLayerIndex("Gestos");
        }

        private void OnEnable()
        {
            inventory.Collected += CollectItem;
            projector = FindAnyObjectByType<CinemaProjector>();
            if (projector != null)
                projector.EraChanged += OnEraChanged;
        }

        private void OnDisable()
        {
            inventory.Collected -= CollectItem;
            if (projector != null)
                projector.EraChanged -= OnEraChanged;
            if (body != null && body.gameObject.activeInHierarchy)
                Cancel();
        }

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            if (!movement.isActiveAndEnabled)
            {
                if (!controlsBlocked)
                    Cancel();
                controlsBlocked = true;
                return;
            }

            controlsBlocked = false;
            body.SetBool(Pushing, push.HasPushContact);
        }

        internal void Play(LiaGesture gesture, RaycastHit hit = default)
        {
            if (!isActiveAndEnabled || !movement.isActiveAndEnabled || PauseMenu.BlocksGameplayInput)
                return;

            var state = gesture switch
            {
                LiaGesture.Press => Press,
                LiaGesture.Collect => Collect,
                _ => Reach
            };
            hands?.BeginContact(hit);
            body.CrossFadeInFixedTime(state, .055f, bodyGestures, 0f);
        }

        internal void CollectItem() => Play(LiaGesture.Collect);

        private void Cancel()
        {
            push.ClearPushContact();
            hands?.ClearContact();
            body.SetBool(Pushing, false);
            body.Play(Free, bodyGestures, 0f);
        }

        private void OnEraChanged(CinemaEra _) => Cancel();
    }
}
