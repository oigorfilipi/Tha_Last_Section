using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class ScreeningStation : CinemaInteractable
    {
        [SerializeField] private ScreeningRun run;
        [SerializeField] private ScreeningAction action;
        [SerializeField] private string interactionPrompt;

        public override string Prompt
        {
            get
            {
                if (action == ScreeningAction.Project && !run.HasCue)
                    return "Leia a ficha de projeção no passado";
                if (action != ScreeningAction.Record && action != ScreeningAction.Cue)
                {
                    if (run.IsRevealing)
                        return "Aguarde a revelação do fotograma";
                    if (run.HasImage)
                        return "Fotograma recuperado";
                }
                return interactionPrompt;
            }
        }

        public override void Interact() => run.Interact(action);

        internal override LiaGesture? InteractWithGesture() => run.InteractWithGesture(action);
    }
}
