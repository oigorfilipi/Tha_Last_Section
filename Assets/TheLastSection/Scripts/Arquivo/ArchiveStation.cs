using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class ArchiveStation : CinemaInteractable
    {
        [SerializeField] private ArchiveRun run;
        [SerializeField] private ArchiveAction action;
        [SerializeField, Range(0, 2)] private int slot;
        [SerializeField] private string interactionPrompt;

        public override string Prompt
        {
            get
            {
                if (action == ArchiveAction.Reader)
                {
                    if (run.IsOpen)
                        return "Compartimento aberto";
                    if (!run.HasChart)
                        return "Consulte a ficha no passado";
                }

                if (action == ArchiveAction.Slot)
                {
                    var marker = ArchiveCase.NameOf(run.MarkerAt(slot));
                    if (run.IsOpen)
                        return marker;
                    return run.HasSelection ? "[E] Escolher destino · " + marker : "[E] Selecionar · " + marker;
                }

                return interactionPrompt;
            }
        }

        public override void Interact()
        {
            run.Interact(action, slot);
        }
    }
}
