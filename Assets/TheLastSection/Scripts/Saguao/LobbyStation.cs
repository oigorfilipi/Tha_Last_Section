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
            ? "Encontre o relatório e o depoimento para comparar"
            : interactionPrompt;

        public override void Interact()
        {
            run.Interact(action);
        }
    }
}
