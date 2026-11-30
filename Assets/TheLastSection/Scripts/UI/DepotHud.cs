using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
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
        [SerializeField] private TMP_Text eraLabel;
        [SerializeField] private TMP_Text objectiveLabel;
        [SerializeField] private TMP_Text crateLabel;
        [SerializeField] private TMP_Text clueLabel;
        [SerializeField] private TMP_Text interactionLabel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private TMP_Text heading;
        [SerializeField] private TMP_Text body;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;
        [SerializeField] private Button nextHintButton;

        private readonly PuzzleHintProgress<DepotCase.Step> hints = new();
        private DepotDocument shownDocument;

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (run.Document == DepotDocument.Hint)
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
                if (run.Document == DepotDocument.Diagram)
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
            objectiveLabel.text = step?.Objective ?? "Identifique o destino das caixas";
            clueLabel.text = run.HasDiagram ? "[J] Consultar mapa" : "Mapa pendente";
            if (run.Document == DepotDocument.None && !PauseMenu.IsPaused &&
                nextHintButton != null && step?.HasHints == true)
                clueLabel.text += "   [H] Dicas";
            crateLabel.text = $"Caixas posicionadas  {run.ParkedCount}/2";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.Document == DepotDocument.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownDocument == run.Document)
                return;

            if (shownDocument == DepotDocument.Hint)
                CloseHint();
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

            var showingHint = document == DepotDocument.Hint;
            if (nextHintButton != null)
                nextHintButton.gameObject.SetActive(showingHint && hints.HasMore);

            (heading.text, body.text) = document switch
            {
                DepotDocument.Diagram => (caseData.DiagramTitle, caseData.DiagramBody),
                DepotDocument.Record => (caseData.RecordTitle, caseData.RecordBody),
                DepotDocument.Hint => (hints.Heading, hints.Current.HintAt(hints.Level)),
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
            if (run.Document != DepotDocument.Hint || PauseMenu.BlocksGameplayInput || !hints.RevealNext())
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

        private DepotGoal CurrentGoal()
        {
            if (run.IsRouteOpen)
                return DepotGoal.Transfer;
            if (run.HasBlockedBay)
                return DepotGoal.ClearBay;
            if (run.HasWrongBay)
                return DepotGoal.CheckCode;

            return run.HasDiagram ? DepotGoal.ParkCrates : DepotGoal.FindPlan;
        }
    }
}
