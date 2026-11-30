using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class ScreeningHud : MonoBehaviour
    {
        [SerializeField] private ScreeningRun run;
        [SerializeField] private ScreeningCase caseData;
        [SerializeField] private ScreeningProjection projection;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private TMP_Text eraLabel;
        [SerializeField] private TMP_Text objectiveLabel;
        [SerializeField] private TMP_Text settingsLabel;
        [SerializeField] private TMP_Text cueLabel;
        [SerializeField] private TMP_Text interactionLabel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private TMP_Text heading;
        [SerializeField] private TMP_Text body;
        [SerializeField] private RawImage resultImage;
        [SerializeField] private TMP_Text resultCaption;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;
        [SerializeField] private Button nextHintButton;

        private readonly PuzzleHintProgress<ScreeningCase.Step> hints = new();
        private ScreeningDocument shownDocument;

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (run.Document == ScreeningDocument.Hint)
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
                run.ConsultCue();
            else if (keyboard.hKey.wasPressedThisFrame)
            {
                var step = caseData.GuidanceFor(CurrentGoal());
                if (step?.HasHints == true && nextHintButton != null && run.TryShowHint())
                    hints.Open(step);
            }
        }

        private void LateUpdate()
        {
            var step = caseData.GuidanceFor(CurrentGoal());
            eraLabel.text = run.InPast ? "PASSADO" : "PRESENTE";
            objectiveLabel.text = step?.Objective ?? "Recupere o fotograma da entrega";
            cueLabel.text = run.HasCue ? "[J] Consultar ficha" : "Ficha pendente";
            if (run.Document == ScreeningDocument.None && !PauseMenu.IsPaused &&
                nextHintButton != null && step?.HasHints == true)
                cueLabel.text += "   [H] Dicas";
            settingsLabel.text = $"Lente  {(int)projection.Lens} mm     Fotograma  {(int)projection.Frame}";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.Document == ScreeningDocument.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownDocument == run.Document)
                return;

            if (shownDocument == ScreeningDocument.Hint)
                CloseHint();
            shownDocument = run.Document;
            ShowDocument(shownDocument);
        }

        private void ShowDocument(ScreeningDocument document)
        {
            if (document == ScreeningDocument.None)
            {
                overlay.SetActive(false);
                return;
            }

            var showingHint = document == ScreeningDocument.Hint;
            if (nextHintButton != null)
                nextHintButton.gameObject.SetActive(showingHint && hints.HasMore);

            (heading.text, body.text) = document switch
            {
                ScreeningDocument.Cue => (caseData.CueTitle, caseData.CueBody),
                ScreeningDocument.Record => (caseData.RecordTitle, caseData.RecordBody),
                ScreeningDocument.Hint => (hints.Heading, hints.Current.HintAt(hints.Level)),
                _ => (caseData.OpeningTitle, caseData.OpeningBody)
            };
            var result = document == ScreeningDocument.Record;
            body.enabled = !result;
            resultImage.enabled = result;
            resultImage.texture = result ? caseData.DeliveryImage : null;
            resultCaption.enabled = result;
            resultCaption.text = result ? caseData.RecordBody : string.Empty;
            closeButton.SetActive(!result);
            resultButtons.SetActive(result);
            overlay.SetActive(true);
            if (showingHint)
                EventSystem.current?.SetSelectedGameObject(closeButton);
        }

        public void RevealNextHint()
        {
            if (run.Document != ScreeningDocument.Hint || PauseMenu.BlocksGameplayInput || !hints.RevealNext())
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

        private ScreeningGoal CurrentGoal()
        {
            if (!run.HasCue)
                return ScreeningGoal.FindCue;

            return projection.Result switch
            {
                ScreeningResult.WrongFrame => ScreeningGoal.ReviewFrame,
                ScreeningResult.OutOfFocus => ScreeningGoal.ReviewFocus,
                ScreeningResult.Revealing => ScreeningGoal.WaitForImage,
                ScreeningResult.Recovered => ScreeningGoal.ReadRecord,
                _ => ScreeningGoal.PrepareProjection
            };
        }
    }
}
