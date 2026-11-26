using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider), typeof(Animator))]
    public sealed class TicketOfficeDrawer : CinemaInteractable
    {
        private static readonly int OpenState = Animator.StringToHash("Base Layer.Abrir");

        [SerializeField] private TicketOfficeRun run;
        [SerializeField] private Animator animator;
        [SerializeField] private DrawerPosition drawer;
        [SerializeField] private string drawerName;

        public override string Prompt
        {
            get
            {
                if (run.IsDrawerSelected(drawer))
                    return run.IsDrawerOpen ? "Registro disponível nesta gaveta" : "Gaveta abrindo…";

                if (run.IsOpeningDrawer || run.IsDrawerOpen)
                    return drawerName;


                return run.HasRequiredClues ? "[E] " + drawerName : "Leia as duas pistas antes de abrir";
            }
        }

        private void Update()
        {
            if (!run.IsOpeningDrawer || !run.IsDrawerSelected(drawer))
                return;

            var state = animator.GetCurrentAnimatorStateInfo(0);
            if (state.fullPathHash == OpenState && state.normalizedTime >= 1f)
                run.RevealRecord(drawer);
        }

        public override void Interact() => InteractWithGesture();

        internal override LiaGesture? InteractWithGesture()
        {
            if (!run.TryOpenDrawer(drawer))
                return null;

            animator.Play(OpenState, 0, 0f);
            return LiaGesture.Reach;
        }
    }
}
