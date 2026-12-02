using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class TicketOfficeEvidence : CinemaInteractable
    {
        [SerializeField] private TicketOfficeRun run;
        [SerializeField] private TicketOfficeDocument document;
        [SerializeField] private string interactionPrompt;

        public override string Prompt => interactionPrompt;

        public override void Interact()
        {
            run.Read(document);
        }
    }
}
