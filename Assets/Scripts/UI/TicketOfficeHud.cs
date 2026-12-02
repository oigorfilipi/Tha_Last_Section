using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class TicketOfficeHud : MonoBehaviour
    {
        [SerializeField] private TicketOfficeRun run;
        [SerializeField] private TicketOfficeCase caseData;
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private TMP_Text eraLabel;
        [SerializeField] private TMP_Text objectiveLabel;
        [SerializeField] private TMP_Text clueLabel;
        [SerializeField] private TMP_Text interactionLabel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private TMP_Text heading;
        [SerializeField] private TMP_Text body;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;
        [SerializeField] private Button nextHintButton;

        private readonly PuzzleHintProgress<TicketOfficeCase.Step> hints = new();
        private TicketOfficeDocument shownDocument;

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (run.Document == TicketOfficeDocument.Hint)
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
                if (run.Document == TicketOfficeDocument.Notes)
                    run.CloseDocument();
                else
                    run.ShowNotes();
            }
            else if (keyboard.hKey.wasPressedThisFrame)
            {
                var step = CurrentGuidance(projector.CurrentEra == CinemaEra.Past);
                if (step?.HasHints == true && nextHintButton != null && run.TryShowHint())
                    hints.Open(step);
            }
        }

        private void LateUpdate()
        {
            var inPast = projector.CurrentEra == CinemaEra.Past;
            var step = CurrentGuidance(inPast);
            eraLabel.text = inPast ? "PASSADO" : "PRESENTE";
            if (inPast && (run.IsOpeningDrawer || run.IsDrawerOpen))
                objectiveLabel.text = "Volte ao Presente para recuperar o registro";
            else if (!inPast && run.TriedWrongDrawer)
                objectiveLabel.text = "Essa gaveta está fechada. Reveja as pistas com [J].";
            else
                objectiveLabel.text = step?.Objective ?? "Investigue os arquivos da sessão";
            var found = (run.HasTicket ? 1 : 0) + (run.HasMap ? 1 : 0);
            clueLabel.text = found > 0 ? $"Pistas  {found}/2   [J] Consultar" : "Pistas  0/2";
            if (run.Document == TicketOfficeDocument.None && !PauseMenu.IsPaused &&
                nextHintButton != null && step?.HasHints == true)
                clueLabel.text += "   [H] Dicas";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.Document == TicketOfficeDocument.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownDocument == run.Document)
                return;

            if (shownDocument == TicketOfficeDocument.Hint)
                CloseHint();
            shownDocument = run.Document;
            ShowDocument(shownDocument);
        }

        private void ShowDocument(TicketOfficeDocument document)
        {
            if (document == TicketOfficeDocument.None)
            {
                overlay.SetActive(false);
                return;
            }

            var showingHint = document == TicketOfficeDocument.Hint;
            if (nextHintButton != null)
                nextHintButton.gameObject.SetActive(showingHint && hints.HasMore);

            (heading.text, body.text) = document switch
            {
                TicketOfficeDocument.Opening => (caseData.OpeningTitle, caseData.OpeningBody),
                TicketOfficeDocument.Ticket => (caseData.TicketTitle, caseData.TicketBody),
                TicketOfficeDocument.Map => (caseData.MapTitle, caseData.MapBody),
                TicketOfficeDocument.Record => (caseData.RecordTitle, caseData.RecordBody),
                TicketOfficeDocument.Hint => (hints.Heading, hints.Current.HintAt(hints.Level)),
                _ => ("Pistas da bilheteria", Notes())
            };
            closeButton.SetActive(!run.IsComplete);
            resultButtons.SetActive(run.IsComplete);
            overlay.SetActive(true);
            if (showingHint)
                EventSystem.current?.SetSelectedGameObject(closeButton);
        }

        public void RevealNextHint()
        {
            if (run.Document != TicketOfficeDocument.Hint || PauseMenu.BlocksGameplayInput || !hints.RevealNext())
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

        private string Notes()
        {
            var ticket = run.HasTicket ? caseData.TicketTitle + "\n" + caseData.TicketBody : "Canhoto pendente.";
            var map = run.HasMap ? caseData.MapTitle + "\n" + caseData.MapBody : "Mapa de assentos pendente.";
            return ticket + "\n\n" + map;
        }

        private TicketOfficeCase.Step CurrentGuidance(bool inPast)
        {
            var goal = CurrentGoal(inPast);
            return caseData.GuidanceFor(goal);
        }

        private TicketOfficeGoal CurrentGoal(bool inPast)
        {
            if (inPast && !run.HasMap)
                return TicketOfficeGoal.FindMap;
            if (!run.HasTicket)
                return TicketOfficeGoal.FindTicket;
            if (!run.HasMap)
                return TicketOfficeGoal.FindMap;
            if (run.IsOpeningDrawer)
                return TicketOfficeGoal.WaitForDrawer;

            return run.IsDrawerOpen ? TicketOfficeGoal.RecoverRecord : TicketOfficeGoal.LocateDrawer;
        }
    }
}
