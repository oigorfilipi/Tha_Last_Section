using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class ArchiveHud : MonoBehaviour
    {
        [SerializeField] private ArchiveRun run;
        [SerializeField] private ArchiveCase caseData;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private TMP_Text eraLabel;
        [SerializeField] private TMP_Text objectiveLabel;
        [SerializeField] private TMP_Text arrangementLabel;
        [SerializeField] private TMP_Text chartLabel;
        [SerializeField] private TMP_Text interactionLabel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private TMP_Text heading;
        [SerializeField] private TMP_Text body;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;
        [SerializeField] private Button nextPhaseButton;
        [SerializeField] private Button replayButton;
        [SerializeField] private Button nextHintButton;
        [SerializeField] private Text readerOrderLabel;

        private readonly PuzzleHintProgress<ArchiveCase.Step> hints = new();
        private ArchiveView shownView;

        private void Awake()
        {
            if (readerOrderLabel != null)
                readerOrderLabel.text = caseData.ReaderOrder;
        }

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (run.View == ArchiveView.Hint)
            {
                if (shownView != ArchiveView.Hint)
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
                run.ConsultChart();
            else if (keyboard.hKey.wasPressedThisFrame)
            {
                var step = caseData.GuidanceFor(CurrentGoal());
                if (step?.HasHints == true && nextHintButton != null && run.TryShowHint())
                    hints.Open(step);
            }
        }

        private void LateUpdate()
        {
            eraLabel.text = run.InPast ? "PASSADO" : "PRESENTE";
            var step = caseData.GuidanceFor(CurrentGoal());
            objectiveLabel.text = run.InPast && run.HasSelection
                ? "Escolha o segundo porta-rolos"
                : step?.Objective ?? "Descubra como liberar o armário";
            arrangementLabel.text = $"1 {NameAt(0)}  ·  2 {NameAt(1)}  ·  3 {NameAt(2)}";
            chartLabel.text = run.HasChart ? "[J] Consultar ficha" : "Ficha pendente";
            if (run.View == ArchiveView.None && !PauseMenu.IsPaused && nextHintButton != null && step?.HasHints == true)
                chartLabel.text += "   [H] Dicas";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.View == ArchiveView.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownView != run.View)
            {
                if (shownView == ArchiveView.Hint)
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
                ArchiveView.Hint => overlay,
                ArchiveView.Record => resultButtons,
                _ => null
            };
            var events = EventSystem.current;
            if (panel == null || events == null)
                return;

            var selected = events.currentSelectedGameObject;
            if (selected != null && selected.activeInHierarchy && selected.transform.IsChildOf(panel.transform) &&
                selected.GetComponent<Button>()?.IsInteractable() == true)
                return;

            var button = shownView == ArchiveView.Hint
                ? closeButton.GetComponent<Button>()
                : nextPhaseButton.IsInteractable() ? nextPhaseButton : replayButton;
            events.SetSelectedGameObject(button.gameObject);
        }

        private string NameAt(int index) => ArchiveCase.NameOf(run.MarkerAt(index));

        private ArchiveGoal CurrentGoal()
        {
            if (run.IsOpen)
                return ArchiveGoal.CollectReel;
            if (run.IsOpening)
                return ArchiveGoal.WaitForHatch;
            if (!run.HasChart)
                return ArchiveGoal.FindChart;
            if (run.ReaderRejected)
                return ArchiveGoal.Retry;

            return run.InPast ? ArchiveGoal.Arrange : ArchiveGoal.CheckReader;
        }

        public void RevealNextHint()
        {
            if (run.View != ArchiveView.Hint || PauseMenu.BlocksGameplayInput || !hints.RevealNext())
                return;

            heading.text = hints.Heading;
            body.text = hints.Current.HintAt(hints.Level);
            if (!hints.HasMore && EventSystem.current?.currentSelectedGameObject == nextHintButton.gameObject)
                EventSystem.current.SetSelectedGameObject(closeButton);
            nextHintButton.gameObject.SetActive(hints.HasMore);
        }

        private void ShowView(ArchiveView view)
        {
            var showingHint = view == ArchiveView.Hint;
            if (nextHintButton != null)
                nextHintButton.gameObject.SetActive(showingHint && hints.HasMore);
            overlay.SetActive(view != ArchiveView.None);
            if (view == ArchiveView.None)
            {
                var events = EventSystem.current;
                var selected = events?.currentSelectedGameObject;
                if (selected != null && selected.transform.IsChildOf(overlay.transform))
                    events.SetSelectedGameObject(null);
                return;
            }

            (heading.text, body.text) = view switch
            {
                ArchiveView.Chart => (caseData.ChartTitle, caseData.ChartBody),
                ArchiveView.Record => (caseData.RecordTitle, caseData.RecordBody),
                ArchiveView.Hint => (hints.Heading, hints.Current.HintAt(hints.Level)),
                _ => (caseData.OpeningTitle, caseData.OpeningBody)
            };

            var showingRecord = view == ArchiveView.Record;
            closeButton.SetActive(!showingRecord);
            resultButtons.SetActive(showingRecord);
            if (showingHint)
                EventSystem.current?.SetSelectedGameObject(closeButton);
        }
    }
}
