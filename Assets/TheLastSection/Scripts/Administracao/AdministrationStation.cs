using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class AdministrationStation : CinemaInteractable
    {
        [SerializeField] private AdministrationRun run;
        [SerializeField] private AdministrationAction action;
        [SerializeField] private string interactionPrompt;

        public override string Prompt
        {
            get
            {
                if (action != AdministrationAction.Board)
                    return interactionPrompt;
                if (run.IsDrawerOpen)
                    return "Leia o protocolo na gaveta";
                if (run.IsOpeningDrawer)
                    return "Aguarde a abertura da gaveta";
                return run.HasAllFiles ? interactionPrompt : "Reúna os três documentos para ordenar";
            }
        }

        public override void Interact()
        {
            run.Interact(action);
        }
    }
}
