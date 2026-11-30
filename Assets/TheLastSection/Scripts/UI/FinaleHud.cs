using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class FinaleHud : MonoBehaviour
    {
        [SerializeField] private FinaleRun run;
        [SerializeField] private FinaleCase caseData;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private GameObject gameplayHud;
        [SerializeField] private TMP_Text eraLabel;
        [SerializeField] private TMP_Text objectiveLabel;
        [SerializeField] private TMP_Text reelsLabel;
        [SerializeField] private TMP_Text alignmentLabel;
        [SerializeField] private TMP_Text interactionLabel;
        [SerializeField] private GameObject subtitles;
        [SerializeField] private GameObject overlay;
        [SerializeField] private TMP_Text heading;
        [SerializeField] private TMP_Text body;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;
        [SerializeField] private Button endCampaignButton;
        [SerializeField] private Button nextHintButton;
        [SerializeField] private Text maskPlate;
        [SerializeField] private Text screeningPlate;

        private readonly PuzzleHintProgress<FinaleCase.Step> hints = new();
        private FinaleView shownView;

        private void Awake()
        {
            if (maskPlate != null)
                maskPlate.text = caseData.MaskPlate;
            if (screeningPlate != null)
                screeningPlate.text = caseData.ScreeningPlate;
        }

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (run.View == FinaleView.Hint)
            {
                if (shownView != FinaleView.Hint)
                    return;

                if (keyboard.hKey.wasPressedThisFrame)
                    RevealNextHint();
                else if (keyboard.enterKey.wasPressedThisFrame &&
                    EventSystem.current?.currentSelectedGameObject != nextHintButton.gameObject)
                    run.CloseDocument();
                return;
            }

            if (keyboard.enterKey.wasPressedThisFrame)
                run.CloseDocument();
            else if (keyboard.jKey.wasPressedThisFrame)
                run.ConsultCue();
            else if (keyboard.hKey.wasPressedThisFrame && nextHintButton != null)
            {
                var step = caseData.GuidanceFor(CurrentGoal());
                if (step != null && run.TryShowHint())
                    hints.Open(step);
            }
        }

        private void LateUpdate()
        {
            eraLabel.text = run.InPast ? "PASSADO" : "PRESENTE";
            var step = caseData.GuidanceFor(CurrentGoal());
            objectiveLabel.text = step?.Objective ?? "Prepare a última exibição";
            reelsLabel.text = $"Rolos montados  {(run.HasMountedA ? 1 : 0) + (run.HasMountedB ? 1 : 0)}/2";
            alignmentLabel.text = run.Mask == FinaleMask.None ? "Máscara pendente" : $"Máscara {(int)run.Mask}";
            if (run.HasReelB)
                alignmentLabel.text += "   [J] Anotação";
            if (run.View == FinaleView.None && !PauseMenu.IsPaused && nextHintButton != null && step != null)
                alignmentLabel.text += "   [H] Dicas";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.View == FinaleView.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownView != run.View)
            {
                if (shownView == FinaleView.Hint)
                    hints.Close();
                shownView = run.View;
                ShowView(shownView);
            }

            if (!PauseMenu.BlocksGameplayInput)
                RestorePanelFocus();
        }

        private void RestorePanelFocus()
        {
            var panel = shownView switch
            {
                FinaleView.Hint => overlay,
                FinaleView.Ending => resultButtons,
                _ => null
            };
            var events = EventSystem.current;
            if (panel == null || events == null)
                return;

            var selected = events.currentSelectedGameObject;
            if (selected == null || !selected.activeInHierarchy || !selected.transform.IsChildOf(panel.transform))
                events.SetSelectedGameObject(shownView == FinaleView.Hint ? closeButton : endCampaignButton.gameObject);
        }

        private FinaleGoal CurrentGoal()
        {
            if (!run.HasReelA)
                return FinaleGoal.FindReel;
            if (run.ProjectionRejected)
                return FinaleGoal.Retry;
            if (run.InPast)
                return FinaleGoal.Prepare;
            if (run.HasMountedA && !run.HasReelB)
                return FinaleGoal.MissingReel;
            if (!run.HasMountedA || !run.HasMountedB)
                return FinaleGoal.Mount;

            return FinaleGoal.Screen;
        }

        public void RevealNextHint()
        {
            if (run.View != FinaleView.Hint || PauseMenu.BlocksGameplayInput || !hints.RevealNext())
                return;

            heading.text = hints.Heading;
            body.text = caseData.HintAt(hints.Current, hints.Level);
            if (!hints.HasMore && EventSystem.current?.currentSelectedGameObject == nextHintButton.gameObject)
                EventSystem.current.SetSelectedGameObject(closeButton);
            nextHintButton.gameObject.SetActive(hints.HasMore);
        }

        private void ShowView(FinaleView view)
        {
            var inFilm = view == FinaleView.Screening;
            var finished = view == FinaleView.Ending;
            var showingHint = view == FinaleView.Hint;
            if (nextHintButton != null)
                nextHintButton.gameObject.SetActive(showingHint && hints.HasMore);
            gameplayHud.SetActive(!inFilm && !finished);
            subtitles.SetActive(inFilm);
            var reading = view != FinaleView.None && !inFilm;
            overlay.SetActive(reading);
            if (!reading)
            {
                var events = EventSystem.current;
                var selected = events?.currentSelectedGameObject;
                if (selected != null && selected.transform.IsChildOf(overlay.transform))
                    events.SetSelectedGameObject(null);
                return;
            }

            (heading.text, body.text) = view switch
            {
                FinaleView.Cue => (caseData.CueTitle, caseData.CueBody),
                FinaleView.Ending => (caseData.EndingTitle, caseData.EndingBody),
                FinaleView.Hint => (hints.Heading, caseData.HintAt(hints.Current, hints.Level)),
                _ => (caseData.OpeningTitle, caseData.OpeningBody)
            };
            closeButton.SetActive(!finished);
            resultButtons.SetActive(finished);
            if (showingHint)
                EventSystem.current?.SetSelectedGameObject(closeButton);
        }
    }
}
