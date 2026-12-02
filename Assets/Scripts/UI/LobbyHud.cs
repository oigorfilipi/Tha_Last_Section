using TMPro;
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
        [SerializeField] private TMP_Text eraLabel;
        [SerializeField] private TMP_Text objectiveLabel;
        [SerializeField] private TMP_Text evidenceLabel;
        [SerializeField] private TMP_Text interactionLabel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private TMP_Text heading;
        [SerializeField] private TMP_Text body;
        [SerializeField] private RawImage photo;
        [SerializeField] private TMP_Text photoCaption;
        [SerializeField] private GameObject comparison;
        [SerializeField] private TMP_Text comparisonBody;
        [SerializeField] private TMP_Text feedback;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;
        [SerializeField] private Button firstComparisonButton;
        [SerializeField] private Button nextPhaseButton;
        [SerializeField] private Button replayButton;
        [SerializeField] private Button nextHintButton;
        [SerializeField] private GameObject witnessPanel;
        [SerializeField] private TMP_Text witnessHeading;
        [SerializeField] private TMP_Text witnessBody;
        [SerializeField] private Button witnessCloseButton;

        private readonly PuzzleHintProgress<LobbyCase.Step> hints = new();
        private LobbyDocument shownDocument;
        private GameObject comparisonSelection;

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (run.Document == LobbyDocument.Hint)
            {
                // Submit can open the hint before this Update runs.
                if (shownDocument != LobbyDocument.Hint)
                    return;

                if (keyboard.hKey.wasPressedThisFrame)
                    RevealNextHint();
                else if (keyboard.enterKey.wasPressedThisFrame &&
                    EventSystem.current?.currentSelectedGameObject != nextHintButton.gameObject)
                    run.CloseDocument();
                return;
            }

            if (keyboard.enterKey.wasPressedThisFrame && run.Document != LobbyDocument.Comparison)
                run.CloseDocument();
            else if (keyboard.jKey.wasPressedThisFrame)
                run.ConsultPhoto();
            else if (keyboard.hKey.wasPressedThisFrame)
                ShowHint();
        }

        private void LateUpdate()
        {
            eraLabel.text = run.InPast ? "PASSADO" : "PRESENTE";
            objectiveLabel.text = caseData.GuidanceFor(CurrentGoal())?.Objective ?? "Investigue o que voltou à tela";
            evidenceLabel.text = $"Fontes consultadas  {run.SourceCount}/{LobbyRun.RequiredSources}";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.Document == LobbyDocument.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownDocument != run.Document)
            {
                if (shownDocument == LobbyDocument.Hint)
                    hints.Close();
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
                LobbyDocument.Hint => overlay,
                LobbyDocument.Witness => witnessPanel,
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
            else if (shownDocument == LobbyDocument.Hint)
                button = closeButton.GetComponent<Button>();
            else if (shownDocument == LobbyDocument.Witness)
                button = witnessCloseButton;

            events.SetSelectedGameObject(button.gameObject);
        }

        private LobbyGoal CurrentGoal()
        {
            if (run.CanCompare)
                return run.IncorrectChoice ? LobbyGoal.Review : LobbyGoal.Compare;
            if (!run.HasReport && !run.HasWitness)
                return LobbyGoal.FindSources;
            if (!run.HasProgram)
                return LobbyGoal.FindProgram;

            return run.HasReport ? LobbyGoal.FindWitness : LobbyGoal.FindReport;
        }

        public void ShowHint()
        {
            if (PauseMenu.BlocksGameplayInput || nextHintButton == null)
                return;

            var step = caseData.GuidanceFor(CurrentGoal());
            var wasComparing = run.Document == LobbyDocument.Comparison;
            if (step?.HasHints != true || !run.TryShowHint())
                return;

            comparisonSelection = wasComparing ? EventSystem.current?.currentSelectedGameObject : null;
            hints.Open(step);
        }

        public void RevealNextHint()
        {
            if (run.Document != LobbyDocument.Hint || PauseMenu.BlocksGameplayInput || !hints.RevealNext())
                return;

            heading.text = hints.Heading;
            body.text = hints.Current.HintAt(hints.Level);
            if (!hints.HasMore && EventSystem.current?.currentSelectedGameObject == nextHintButton.gameObject)
                EventSystem.current.SetSelectedGameObject(closeButton);
            nextHintButton.gameObject.SetActive(hints.HasMore);
        }

        private void ShowDocument(LobbyDocument document)
        {
            var showingHint = document == LobbyDocument.Hint;
            if (nextHintButton != null)
                nextHintButton.gameObject.SetActive(showingHint && hints.HasMore);
            var showingWitness = document == LobbyDocument.Witness && witnessPanel != null;
            if (witnessPanel != null)
                witnessPanel.SetActive(showingWitness);
            overlay.SetActive(document != LobbyDocument.None && !showingWitness);

            if (showingWitness)
            {
                witnessHeading.text = caseData.WitnessTitle;
                witnessBody.text = caseData.WitnessBody;
                return;
            }
            if (document == LobbyDocument.None)
            {
                var events = EventSystem.current;
                var selected = events?.currentSelectedGameObject;
                if (selected != null && (selected.transform.IsChildOf(overlay.transform) ||
                    (witnessPanel != null && selected.transform.IsChildOf(witnessPanel.transform))))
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
                LobbyDocument.Program => (caseData.ProgramTitle, caseData.ProgramBody),
                LobbyDocument.Hint => (hints.Heading, hints.Current.HintAt(hints.Level)),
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
                comparisonBody.text = $"<b>{caseData.ReportTitle}</b>\n{caseData.ReportBody}\n\n" +
                    $"<b>{caseData.WitnessTitle}</b>\n{caseData.WitnessBody}\n\n" +
                    $"<b>{caseData.ProgramTitle}</b>\n{caseData.ProgramBody}";
            closeButton.SetActive(!showingRecord && !comparing);
            resultButtons.SetActive(showingRecord);

            if (showingHint)
                EventSystem.current?.SetSelectedGameObject(closeButton);
            else if (comparing && comparisonSelection != null)
            {
                EventSystem.current?.SetSelectedGameObject(comparisonSelection);
                comparisonSelection = null;
            }
        }
    }
}
