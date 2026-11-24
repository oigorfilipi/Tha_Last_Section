using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class LobbyHud : MonoBehaviour
    {
        [SerializeField] private LobbyRun run;
        [SerializeField] private LobbyCase caseData;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private Text eraLabel;
        [SerializeField] private Text objectiveLabel;
        [SerializeField] private Text evidenceLabel;
        [SerializeField] private Text interactionLabel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text heading;
        [SerializeField] private Text body;
        [SerializeField] private RawImage photo;
        [SerializeField] private Text photoCaption;
        [SerializeField] private GameObject comparison;
        [SerializeField] private Text comparisonBody;
        [SerializeField] private Text feedback;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;
        [SerializeField] private Button firstComparisonButton;
        [SerializeField] private Button nextPhaseButton;
        [SerializeField] private Button replayButton;

        private LobbyDocument shownDocument;

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (keyboard.enterKey.wasPressedThisFrame && run.Document != LobbyDocument.Comparison)
                run.CloseDocument();
            if (keyboard.jKey.wasPressedThisFrame)
                run.ConsultPhoto();
        }

        private void LateUpdate()
        {
            eraLabel.text = run.InPast ? "PASSADO" : "PRESENTE";
            objectiveLabel.text = Objective();
            evidenceLabel.text = $"Fontes consultadas  {(run.HasReport ? 1 : 0) + (run.HasWitness ? 1 : 0)}/2";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.Document == LobbyDocument.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownDocument != run.Document)
            {
                shownDocument = run.Document;
                ShowDocument(shownDocument);
            }

            if (shownDocument == LobbyDocument.Comparison)
                feedback.enabled = run.IncorrectChoice;

            RestorePanelFocus();
        }

        private void RestorePanelFocus()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var panel = shownDocument switch
            {
                LobbyDocument.Comparison => comparison,
                LobbyDocument.Record => resultButtons,
                _ => null
            };
            var events = EventSystem.current;
            if (panel == null || events == null)
                return;

            var selected = events.currentSelectedGameObject;
            if (selected != null && selected.activeInHierarchy && selected.transform.IsChildOf(panel.transform))
                return;

            var button = firstComparisonButton;
            if (shownDocument == LobbyDocument.Record)
                button = nextPhaseButton.IsInteractable() ? nextPhaseButton : replayButton;

            events.SetSelectedGameObject(button.gameObject);
        }

        private string Objective()
        {
            if (run.CanCompare)
                return run.InPast ? "Volte ao presente com o depoimento" : "Compare as duas versões na mesa ao fundo";
            if (run.InPast)
                return run.HasWitness ? "Volte ao presente e leia o relatório" : "Encontre a mulher de casaco claro à esquerda";
            return run.HasReport ? "Volte ao passado para encontrar a testemunha" : "Leia o relatório ao público no mural à direita";
        }

        private void ShowDocument(LobbyDocument document)
        {
            overlay.SetActive(document != LobbyDocument.None);
            if (document == LobbyDocument.None)
            {
                var events = EventSystem.current;
                var selected = events?.currentSelectedGameObject;
                if (selected != null && selected.transform.IsChildOf(overlay.transform))
                    events.SetSelectedGameObject(null);
                return;
            }

            (heading.text, body.text) = document switch
            {
                LobbyDocument.Report => (caseData.ReportTitle, caseData.ReportBody),
                LobbyDocument.Witness => (caseData.WitnessTitle, caseData.WitnessBody),
                LobbyDocument.Photo => (caseData.PhotoTitle, string.Empty),
                LobbyDocument.Comparison => (caseData.ComparisonTitle, string.Empty),
                LobbyDocument.Record => (caseData.RecordTitle, caseData.RecordBody),
                LobbyDocument.Receipt => (caseData.ReceiptTitle, caseData.ReceiptBody),
                _ => (caseData.OpeningTitle, caseData.OpeningBody)
            };

            var showingPhoto = document == LobbyDocument.Photo;
            var comparing = document == LobbyDocument.Comparison;
            var showingRecord = document == LobbyDocument.Record;
            body.enabled = !showingPhoto && !comparing;
            photo.enabled = showingPhoto;
            photo.texture = showingPhoto ? caseData.WitnessPhoto : null;
            photoCaption.enabled = showingPhoto;
            photoCaption.text = showingPhoto ? caseData.PhotoCaption : string.Empty;
            comparison.SetActive(comparing);
            comparisonBody.enabled = comparing;
            if (comparing)
                comparisonBody.text = $"{caseData.ReportTitle}\n{caseData.ReportBody}\n\n{caseData.WitnessTitle}\n{caseData.WitnessBody}";
            closeButton.SetActive(!showingRecord && !comparing);
            resultButtons.SetActive(showingRecord);
        }
    }
}
