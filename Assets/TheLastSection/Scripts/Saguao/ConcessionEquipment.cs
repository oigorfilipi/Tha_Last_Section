using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Animator), typeof(BoxCollider))]
    public sealed class ConcessionEquipment : CinemaInteractable
    {
        private static readonly int Open = Animator.StringToHash("Base Layer.Abrir");
        private static readonly int Close = Animator.StringToHash("Base Layer.Fechar");
        private static readonly int Operate = Animator.StringToHash("Base Layer.Acionar");

        [SerializeField] private string openPrompt = "[E] Abrir";
        [SerializeField] private string closePrompt = "[E] Fechar";
        [SerializeField] private bool returnsAutomatically;

        private Animator animator;
        private bool isOpen;
        private int lastInteractionFrame = -1;

        private void Awake() => animator = GetComponent<Animator>();

        public override string Prompt => IsMoving ? "Em movimento" : isOpen ? closePrompt : openPrompt;

        private bool IsMoving
        {
            get
            {
                if (lastInteractionFrame == Time.frameCount)
                    return true;

                var state = animator.GetCurrentAnimatorStateInfo(0);
                return state.normalizedTime < 1f &&
                    (state.fullPathHash == Open || state.fullPathHash == Close || state.fullPathHash == Operate);
            }
        }

        public override void Interact() => InteractWithGesture();

        internal override LiaGesture? InteractWithGesture()
        {
            if (IsMoving)
                return null;

            lastInteractionFrame = Time.frameCount;
            if (returnsAutomatically)
            {
                animator.Play(Operate, 0, 0f);
                return LiaGesture.Press;
            }

            isOpen = !isOpen;
            animator.Play(isOpen ? Open : Close, 0, 0f);
            return LiaGesture.Reach;
        }
    }
}
