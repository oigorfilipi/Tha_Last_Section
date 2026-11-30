using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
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
        [SerializeField] private TMP_Text eraLabel;
        [SerializeField] private TMP_Text objectiveLabel;
        [SerializeField] private TMP_Text circuitLabel;
        [SerializeField] private TMP_Text clueLabel;
        [SerializeField] private TMP_Text interactionLabel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private TMP_Text heading;
        [SerializeField] private TMP_Text body;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;
        [SerializeField] private Button nextHintButton;

        private readonly PuzzleHintProgress<MaintenanceCase.Step> hints = new();
        private MaintenanceDocument shownDocument;

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (run.Document == MaintenanceDocument.Hint)
            {
                if (keyboard.hKey.wasPressedThisFrame)
                    RevealNextHint();
                else if (keyboard.enterKey.wasPressedThisFrame &&
                    EventSystem.current?.currentSelectedGameObject != nextHintButton.gameObject)
                    run.CloseDocument();
                return;
            }

            if (keyboard.enterKey.wasPressedThisFrame)
            {
                run.CloseDocument();
                return;
            }

            if (keyboard.jKey.wasPressedThisFrame)
            {
                if (run.Document == MaintenanceDocument.Diagram)
                    run.CloseDocument();
                else
                    run.ShowDiagram();
            }
            else if (keyboard.hKey.wasPressedThisFrame)
            {
                var step = caseData.GuidanceFor(CurrentGoal());
                if (step?.HasHints == true && nextHintButton != null && run.TryShowHint())
                    hints.Open(step);
            }
        }

        private void LateUpdate()
        {
            var inPast = projector.CurrentEra == CinemaEra.Past;
            var step = caseData.GuidanceFor(CurrentGoal());
            eraLabel.text = inPast ? "PASSADO" : "PRESENTE";
            objectiveLabel.text = run.TestFailed && !inPast
                ? "Sem continuidade. Confira o horário e os seletores."
                : step?.Objective ?? "Reconstrua o circuito das 22h17";
            clueLabel.text = run.HasDiagram ? "[J] Consultar diagrama" : "Diagrama pendente";
            if (run.Document == MaintenanceDocument.None && !PauseMenu.IsPaused &&
                nextHintButton != null && step?.HasHints == true)
                clueLabel.text += "   [H] Dicas";
            circuitLabel.text = CircuitStatus();
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.Document == MaintenanceDocument.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownDocument == run.Document)
                return;

            if (shownDocument == MaintenanceDocument.Hint)
                CloseHint();
            shownDocument = run.Document;
            ShowDocument(shownDocument);
        }

        private string CircuitStatus()
        {
            if (run.IsPowered)
                return "Linha ativa";
            if (run.IsModuleInstalled)
                return $"Origem  {run.Source}     Destino  {run.Destination}";

            return run.HasModule ? "Módulo em mãos" : "Módulo pendente";
        }

        private void ShowDocument(MaintenanceDocument document)
        {
            if (document == MaintenanceDocument.None)
            {
                overlay.SetActive(false);
                return;
            }

            var showingHint = document == MaintenanceDocument.Hint;
            if (nextHintButton != null)
                nextHintButton.gameObject.SetActive(showingHint && hints.HasMore);

            (heading.text, body.text) = document switch
            {
                MaintenanceDocument.Diagram => (caseData.DiagramTitle, caseData.DiagramBody),
                MaintenanceDocument.Record => (caseData.RecordTitle, caseData.RecordBody),
                MaintenanceDocument.Hint => (hints.Heading, hints.Current.HintAt(hints.Level)),
                _ => (caseData.OpeningTitle, caseData.OpeningBody)
            };
            closeButton.SetActive(!run.IsComplete);
            resultButtons.SetActive(run.IsComplete);
            overlay.SetActive(true);
            if (showingHint)
                EventSystem.current?.SetSelectedGameObject(closeButton);
        }

        public void RevealNextHint()
        {
            if (run.Document != MaintenanceDocument.Hint || PauseMenu.BlocksGameplayInput || !hints.RevealNext())
                return;

            heading.text = hints.Heading;
            body.text = hints.Current.HintAt(hints.Level);
            if (!hints.HasMore && EventSystem.current?.currentSelectedGameObject == nextHintButton.gameObject)
                EventSystem.current.SetSelectedGameObject(closeButton);
            nextHintButton.gameObject.SetActive(hints.HasMore);
        }

        private void CloseHint()
        {
            hints.Close();
            nextHintButton.gameObject.SetActive(false);
            var events = EventSystem.current;
            if (events != null && events.currentSelectedGameObject != null &&
                events.currentSelectedGameObject.transform.IsChildOf(overlay.transform))
                events.SetSelectedGameObject(null);
        }

        private MaintenanceGoal CurrentGoal()
        {
            if (!run.HasModule && !run.HasDiagram)
                return MaintenanceGoal.InspectWorkshop;
            if (!run.HasModule)
                return MaintenanceGoal.FindModule;
            if (!run.HasDiagram)
                return MaintenanceGoal.FindDiagram;
            if (!run.IsModuleInstalled)
                return MaintenanceGoal.InstallModule;
            if (!run.IsPowered)
                return MaintenanceGoal.TraceCircuit;

            return run.IsRecordAvailable ? MaintenanceGoal.ReadRecord : MaintenanceGoal.WaitForRecord;
        }
    }
}
