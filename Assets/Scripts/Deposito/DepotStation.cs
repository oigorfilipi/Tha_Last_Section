using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class DepotStation : CinemaInteractable
    {
        [SerializeField] private DepotRun run;
        [SerializeField] private DepotAction action;
        [SerializeField] private string interactionPrompt;

        public override string Prompt => interactionPrompt;

        public override void Interact() => run.Interact(action);

        internal override LiaGesture? InteractWithGesture() => run.InteractWithGesture(action);
    }
}
