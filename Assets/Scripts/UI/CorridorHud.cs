using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class CorridorHud : MonoBehaviour
    {
        [SerializeField] private CorridorRun run;
        [SerializeField] private CorridorCase caseData;
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private PlayerFlashlight flashlight;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private TMP_Text eraLabel;
        [SerializeField] private TMP_Text objectiveLabel;
        [SerializeField] private TMP_Text marksLabel;
        [SerializeField] private TMP_Text flashlightLabel;
        [SerializeField] private TMP_Text interactionLabel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private TMP_Text heading;
        [SerializeField] private TMP_Text body;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;
        [SerializeField] private Button nextHintButton;

        private readonly PuzzleHintProgress<CorridorCase.Step> hints = new();
        private CorridorDocument shownDocument;

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (run.Document == CorridorDocument.Hint)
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
                if (run.Document == CorridorDocument.RouteNote)
                    run.CloseDocument();
                else
                    run.ShowRouteNote();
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
            objectiveLabel.text = step?.Objective ?? "Descubra como Inês indicou a rota";
            flashlightLabel.text = flashlight.IsHeld
                ? (flashlight.IsOn ? "[F] Desligar lanterna" : "[F] Ligar lanterna")
                : run.HasFlashlight ? "[1] Equipar lanterna" : "Lanterna pendente";
            if (run.HasRouteNote)
                flashlightLabel.text += "   [J] Ficha";
            if (run.Document == CorridorDocument.None && !PauseMenu.IsPaused &&
                nextHintButton != null && step?.HasHints == true)
                flashlightLabel.text += "   [H] Dicas";
            marksLabel.text = $"Marcas registradas  {run.MarksRead}/{run.MarkCount}";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.Document == CorridorDocument.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownDocument == run.Document)
                return;

            if (shownDocument == CorridorDocument.Hint)
                CloseHint();
            shownDocument = run.Document;
            ShowDocument(shownDocument);
        }

        private void ShowDocument(CorridorDocument document)
        {
            if (document == CorridorDocument.None)
            {
                overlay.SetActive(false);
                return;
            }

            var showingHint = document == CorridorDocument.Hint;
            if (nextHintButton != null)
                nextHintButton.gameObject.SetActive(showingHint && hints.HasMore);

            (heading.text, body.text) = document switch
            {
                CorridorDocument.RouteNote => (caseData.RouteNoteTitle, caseData.RouteNoteBody),
                CorridorDocument.Record => (caseData.RecordTitle, caseData.RecordBody),
                CorridorDocument.Hint => (hints.Heading, hints.Current.HintAt(hints.Level)),
                _ => (caseData.OpeningTitle,
                    run.HasFlashlight ? caseData.OpeningBodyWithFlashlight : caseData.OpeningBody)
            };
            var result = document == CorridorDocument.Record;
            closeButton.SetActive(!result);
            resultButtons.SetActive(result);
            overlay.SetActive(true);
            if (showingHint)
                EventSystem.current?.SetSelectedGameObject(closeButton);
        }

        public void RevealNextHint()
        {
            if (run.Document != CorridorDocument.Hint || PauseMenu.BlocksGameplayInput || !hints.RevealNext())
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

        private CorridorGoal CurrentGoal()
        {
            if (run.IsRouteOpen)
                return CorridorGoal.ReadRecord;
            if (!run.HasFlashlight)
                return CorridorGoal.FindFlashlight;

            return run.HasRouteNote ? CorridorGoal.FollowRoute : CorridorGoal.FindNote;
        }
    }
}
