using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(Animator))]
    public sealed class TechnicalDoor : CinemaInteractable
    {
        private static readonly int OpenState = Animator.StringToHash("Base Layer.Abrir");

        [SerializeField] private CinemaRun run;
        [SerializeField] private Animator animator;

        public bool IsOpen { get; private set; }

        public override string Prompt => IsOpen ? "Porta técnica destrancada" :
            run.HasKey ? "[E] Usar chave" : "A porta precisa da chave da cabine";

        public override void Interact() => InteractWithGesture();

        internal override LiaGesture? InteractWithGesture()
        {
            if (!isActiveAndEnabled || IsOpen || !run.HasKey || run.Result != RunResult.Playing)
                return null;

            IsOpen = true;
            animator.Play(OpenState, 0, 0f);
            return LiaGesture.Reach;
        }
    }
}
