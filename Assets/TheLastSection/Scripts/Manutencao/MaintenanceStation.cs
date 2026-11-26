using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class MaintenanceStation : CinemaInteractable
    {
        [SerializeField] private MaintenanceRun run;
        [SerializeField] private MaintenanceAction action;
        [SerializeField] private string interactionPrompt;

        public override string Prompt => interactionPrompt;

        public override void Interact() => run.Interact(action);

        internal override LiaGesture? InteractWithGesture() => run.InteractWithGesture(action);
    }
}
