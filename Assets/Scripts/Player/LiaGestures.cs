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
        private static readonly int Raise = Animator.StringToHash("Lanterna.Equipar");
        private static readonly int Lower = Animator.StringToHash("Lanterna.Guardar");
        private static readonly int Toggle = Animator.StringToHash("Lanterna.Interruptor");
        private static readonly int ToolRest = Animator.StringToHash("Lanterna.Repouso");

        [SerializeField] private Animator body;
        [SerializeField] private Animator hands;
        [SerializeField] private PlayerFlashlight flashlight;

        private FirstPersonController movement;
        private PlayerInventory inventory;
        private PushRigidbody push;
        private CinemaProjector projector;
        private int bodyGestures;
        private int handGestures;
        private int toolGestures;
        private int loweringFrame = -1;
        private bool controlsBlocked;

        private bool CanGesture => isActiveAndEnabled && movement.isActiveAndEnabled && !PauseMenu.BlocksGameplayInput;

        private void Awake()
        {
            movement = GetComponent<FirstPersonController>();
            inventory = GetComponent<PlayerInventory>();
            push = GetComponent<PushRigidbody>();
            bodyGestures = body.GetLayerIndex("Gestos");
            handGestures = hands.GetLayerIndex("Gestos");
            toolGestures = hands.GetLayerIndex("Lanterna");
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
            if (gameObject.activeInHierarchy)
                Cancel();
            else
                loweringFrame = -1;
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
            SetPushPose(push.HasPushContact && !flashlight.IsHeld);
        }

        private void LateUpdate()
        {
            if (PauseMenu.BlocksGameplayInput || loweringFrame < 0 || Time.frameCount == loweringFrame)
                return;

            var state = hands.GetCurrentAnimatorStateInfo(toolGestures);
            if (state.fullPathHash == Lower && state.normalizedTime < .86f)
                return;

            FinishLowering();
        }

        internal void Play(LiaGesture gesture)
        {
            if (!CanGesture)
                return;

            var state = gesture switch
            {
                LiaGesture.Press => Press,
                LiaGesture.Collect => Collect,
                _ => Reach
            };
            body.CrossFadeInFixedTime(state, .055f, bodyGestures, 0f);
            hands.CrossFadeInFixedTime(state, .055f, handGestures, 0f);
        }

        internal void CollectItem() => Play(LiaGesture.Collect);

        internal void EquipFlashlight()
        {
            FinishLowering();
            if (CanGesture)
                hands.Play(Raise, toolGestures, 0f);
        }

        internal bool TryStoreFlashlight()
        {
            if (!CanGesture)
                return false;

            loweringFrame = Time.frameCount;
            hands.Play(Lower, toolGestures, 0f);
            return true;
        }

        internal void ToggleFlashlight()
        {
            if (CanGesture)
                hands.CrossFadeInFixedTime(Toggle, .045f, toolGestures, 0f);
        }

        private void Cancel()
        {
            push.ClearPushContact();
            SetPushPose(false);
            body.Play(Free, bodyGestures, 0f);
            hands.Play(Free, handGestures, 0f);
            hands.Play(ToolRest, toolGestures, 0f);
            FinishLowering();
        }

        private void SetPushPose(bool pushing)
        {
            body.SetBool(Pushing, pushing);
            hands.SetBool(Pushing, pushing);
        }

        private void FinishLowering()
        {
            if (loweringFrame < 0)
                return;

            loweringFrame = -1;
            flashlight.SyncHeldModel();
        }

        private void OnEraChanged(CinemaEra _) => Cancel();
    }
}
