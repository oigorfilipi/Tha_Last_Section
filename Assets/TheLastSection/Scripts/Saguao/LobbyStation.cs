using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class LobbyStation : CinemaInteractable
    {
        [SerializeField] private LobbyRun run;
        [SerializeField] private LobbyAction action;
        [SerializeField] private string interactionPrompt;

        public override string Prompt => action == LobbyAction.Compare && !run.CanCompare
            ? "Reúna o programa, o relatório e o depoimento"
            : interactionPrompt;

        public override void Interact()
        {
            run.Interact(action);
        }
    }
}
