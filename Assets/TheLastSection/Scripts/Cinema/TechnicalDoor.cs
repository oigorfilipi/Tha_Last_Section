using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(Animator), typeof(BoxCollider))]
    public sealed class TechnicalDoor : CinemaInteractable
    {
        private static readonly int OpenState = Animator.StringToHash("Base Layer.Abrir");

        [SerializeField] private CinemaRun run;
        [SerializeField] private Animator animator;
        [SerializeField] private BoxCollider blocker;

        public bool IsOpen { get; private set; }

        public override string Prompt => run.HasKey ? "[E] Usar chave" : "A porta precisa da chave da cabine";

        public override void Interact()
        {
            if (IsOpen || !run.HasKey || run.Result != RunResult.Playing)
                return;

            IsOpen = true;
            blocker.enabled = false;
            animator.Play(OpenState, 0, 0f);
        }
    }
}
