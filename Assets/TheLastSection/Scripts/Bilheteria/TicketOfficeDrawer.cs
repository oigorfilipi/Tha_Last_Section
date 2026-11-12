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

        public override string Prompt => run.IsDrawerOpen ? "Registro disponível" : "[E] " + drawerName;

        public override void Interact()
        {
            if (run.TryOpenDrawer(drawer))
                animator.Play(OpenState, 0, 0f);
        }
    }
}
