using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class FinaleStation : CinemaInteractable
    {
        [SerializeField] private FinaleRun run;
        [SerializeField] private FinaleAction action;
        [SerializeField] private string interactionPrompt;

        public override string Prompt => action switch
        {
            FinaleAction.Align when run.Mask != FinaleMask.None => $"[E] Trocar máscara · {(int)run.Mask}/3",
            FinaleAction.MountA when run.HasMountedA => "Rolo A montado",
            FinaleAction.MountA when !run.HasReelA => "Busque o rolo A na cabine do passado",
            FinaleAction.MountB when run.HasMountedB => "Rolo B montado",
            FinaleAction.MountB when !run.HasReelB => "Recupere o rolo B no Arquivo Fechado",
            FinaleAction.MountB when !run.HasMountedA => "Monte primeiro o rolo A",
            FinaleAction.Start when !run.HasMountedA || !run.HasMountedB => "Monte os dois rolos",
            FinaleAction.Start when run.ProjectionRejected => "Confira a máscara no Passado",
            _ => interactionPrompt
        };

        public override void Interact() => run.Interact(action);

        internal override LiaGesture? InteractWithGesture() => run.InteractWithGesture(action);
    }
}
