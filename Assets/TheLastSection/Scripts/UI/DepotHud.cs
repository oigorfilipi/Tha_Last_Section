using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class DepotHud : MonoBehaviour
    {
        [SerializeField] private DepotRun run;
        [SerializeField] private DepotCase caseData;
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private Text eraLabel;
        [SerializeField] private Text objectiveLabel;
        [SerializeField] private Text crateLabel;
        [SerializeField] private Text clueLabel;
        [SerializeField] private Text interactionLabel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text heading;
        [SerializeField] private Text body;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;

        private DepotDocument shownDocument;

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

            if (run.Document == DepotDocument.Diagram)
                run.CloseDocument();
            else
                run.ShowDiagram();
        }

        private void LateUpdate()
        {
            var inPast = projector.CurrentEra == CinemaEra.Past;
            eraLabel.text = inPast ? "PASSADO" : "PRESENTE";
            objectiveLabel.text = Objective(inPast);
            crateLabel.text = $"Caixas posicionadas  {run.ParkedCount}/2";
            clueLabel.text = run.HasDiagram ? "[J] Consultar mapa de armazenamento" : "Mapa na entrada do passado";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.Document == DepotDocument.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownDocument == run.Document)
                return;

            shownDocument = run.Document;
            ShowDocument(shownDocument);
        }

        private void ShowDocument(DepotDocument document)
        {
            if (document == DepotDocument.None)
            {
                overlay.SetActive(false);
                return;
            }

            (heading.text, body.text) = document switch
            {
                DepotDocument.Diagram => (caseData.DiagramTitle, caseData.DiagramBody),
                DepotDocument.Record => (caseData.RecordTitle, caseData.RecordBody),
                _ => (caseData.OpeningTitle, caseData.OpeningBody)
            };
            closeButton.SetActive(!run.IsComplete);
            resultButtons.SetActive(run.IsComplete);
            overlay.SetActive(true);
        }

        private string Objective(bool inPast)
        {
            if (run.IsRouteOpen)
                return inPast ? "Volte ao presente e atravesse a passagem" : "Siga a passagem e leia a etiqueta de Inês";

            if (!inPast)
                return "Troque para o passado e libere a passagem";

            if (run.HasBlockedBay)
                return "Desobstrua a vaga ou reponha as caixas na entrada";

            if (run.IsLeftBayParked)
                return "Empurre a caixa com círculo para a vaga direita";

            if (run.IsRightBayParked)
                return "Empurre a caixa com quadrado para a vaga esquerda";

            return run.HasDiagram
                ? "Empurre cada caixa para a vaga com o mesmo símbolo"
                : "Leia o mapa ou combine os símbolos das caixas e vagas";
        }
    }
}
