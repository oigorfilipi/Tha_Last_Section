using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class MaintenanceHud : MonoBehaviour
    {
        [SerializeField] private MaintenanceRun run;
        [SerializeField] private MaintenanceCase caseData;
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private Text eraLabel;
        [SerializeField] private Text objectiveLabel;
        [SerializeField] private Text circuitLabel;
        [SerializeField] private Text clueLabel;
        [SerializeField] private Text interactionLabel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text heading;
        [SerializeField] private Text body;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;

        private MaintenanceDocument shownDocument;

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (keyboard.enterKey.wasPressedThisFrame)
                run.CloseDocument();

            if (!keyboard.jKey.wasPressedThisFrame)
                return;

            if (run.Document == MaintenanceDocument.Diagram)
                run.CloseDocument();
            else
                run.ShowDiagram();
        }

        private void LateUpdate()
        {
            var inPast = projector.CurrentEra == CinemaEra.Past;
            eraLabel.text = inPast ? "PASSADO" : "PRESENTE";
            objectiveLabel.text = Objective(inPast);
            clueLabel.text = run.HasDiagram ? "[J] Consultar diagrama" : "Diagrama pendente";
            circuitLabel.text = run.IsModuleInstalled
                ? $"Origem  {run.Source}     Destino  {run.Destination}"
                : run.HasModule ? "Módulo em mãos" : "Módulo na bancada do passado";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.Document == MaintenanceDocument.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownDocument == run.Document)
                return;

            shownDocument = run.Document;
            ShowDocument(shownDocument);
        }

        private void ShowDocument(MaintenanceDocument document)
        {
            if (document == MaintenanceDocument.None)
            {
                overlay.SetActive(false);
                return;
            }

            (heading.text, body.text) = document switch
            {
                MaintenanceDocument.Diagram => (caseData.DiagramTitle, caseData.DiagramBody),
                MaintenanceDocument.Record => (caseData.RecordTitle, caseData.RecordBody),
                _ => (caseData.OpeningTitle, caseData.OpeningBody)
            };
            closeButton.SetActive(!run.IsComplete);
            resultButtons.SetActive(run.IsComplete);
            overlay.SetActive(true);
        }

        private string Objective(bool inPast)
        {
            if (!run.HasDiagram && !run.HasModule)
                return inPast ? "Leia o diagrama e recolha o módulo da bancada" : "Vá ao passado buscar o diagrama e o módulo";

            if (!run.HasDiagram)
                return inPast ? "Leia o diagrama à direita" : "Volte ao passado para ler o diagrama";

            if (!run.HasModule)
                return inPast ? "Recolha o módulo na bancada" : "Volte ao passado para buscar o módulo";

            if (inPast)
                return "Volte ao presente para acessar o quadro";

            if (!run.IsModuleInstalled)
                return "Instale o módulo no encaixe do quadro";

            if (run.IsPowered)
                return run.IsRecordAvailable
                    ? "Leia o registro revelado à direita do quadro"
                    : "Aguarde a abertura do compartimento";

            if (run.TestFailed)
                return "Circuito incompleto. Consulte o diagrama com [J].";

            return "Ajuste os seletores e teste o circuito";
        }
    }
}
