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
                if (run.IsDrawerOpen)
                    return run.IsDrawerOpenAt(drawer) ? "Registro disponível nesta gaveta" : drawerName;

                return run.HasRequiredClues ? "[E] " + drawerName : "Leia as duas pistas antes de abrir";
            }
        }

        public override void Interact()
        {
            if (run.TryOpenDrawer(drawer))
                animator.Play(OpenState, 0, 0f);
        }
    }
}
