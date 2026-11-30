using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class AdministrationHud : MonoBehaviour
    {
        [SerializeField] private AdministrationRun run;
        [SerializeField] private AdministrationCase caseData;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private TMP_Text eraLabel;
        [SerializeField] private TMP_Text objectiveLabel;
        [SerializeField] private TMP_Text fileCountLabel;
        [SerializeField] private TMP_Text interactionLabel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private TMP_Text heading;
        [SerializeField] private TMP_Text body;
        [SerializeField] private GameObject board;
        [SerializeField] private TMP_Text boardStatus;
        [SerializeField] private Button directiveButton;
        [SerializeField] private Button meterButton;
        [SerializeField] private Button reportButton;
        [SerializeField] private TMP_Text directiveTitle;
        [SerializeField] private TMP_Text meterTitle;
        [SerializeField] private TMP_Text reportTitle;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;
        [SerializeField] private Button nextPhaseButton;
        [SerializeField] private Button replayButton;
        [SerializeField] private Button nextHintButton;
        [SerializeField] private Button boardBackButton;

        private readonly PuzzleHintProgress<AdministrationCase.Step> hints = new();
        private AdministrationView shownView;
        private GameObject boardSelection;

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (run.View == AdministrationView.Hint)
            {
                if (shownView != AdministrationView.Hint)
                    return;

                if (keyboard.hKey.wasPressedThisFrame)
                    RevealNextHint();
                else if (keyboard.enterKey.wasPressedThisFrame &&
                    EventSystem.current?.currentSelectedGameObject != nextHintButton.gameObject)
                    run.CloseDocument();
                return;
            }

            if (run.View == AdministrationView.Journal && shownView != AdministrationView.Journal)
                return;

            if (keyboard.enterKey.wasPressedThisFrame && run.View != AdministrationView.Board)
                run.CloseDocument();
            else if (keyboard.jKey.wasPressedThisFrame)
                ToggleJournal();
            else if (keyboard.hKey.wasPressedThisFrame)
                ShowHint();
        }

        private void LateUpdate()
        {
            eraLabel.text = run.InPast ? "PASSADO" : "PRESENTE";
            objectiveLabel.text = run.InPast && (run.IsOpeningDrawer || run.IsDrawerOpen)
                ? "Volte ao Presente para ler o protocolo"
                : caseData.GuidanceFor(CurrentGoal())?.Objective ?? "Investigue a retirada do rolo";
            fileCountLabel.text = $"Documentos consultados  {run.FileCount}/3";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.View == AdministrationView.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownView != run.View)
            {
                if (shownView == AdministrationView.Hint)
                    hints.Close();
                shownView = run.View;
                ShowView(shownView);
            }

            if (shownView == AdministrationView.Board)
                UpdateBoard();

            RestorePanelFocus();
        }

        private void RestorePanelFocus()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var panel = shownView switch
            {
                AdministrationView.Board => board,
                AdministrationView.Record => resultButtons,
                AdministrationView.Hint or AdministrationView.Journal => overlay,
                _ => null
            };
            var events = EventSystem.current;
            if (panel == null || events == null)
                return;

            var selected = events.currentSelectedGameObject;
            if (selected != null && selected.activeInHierarchy && selected.transform.IsChildOf(panel.transform) &&
                selected.GetComponent<Button>()?.IsInteractable() == true)
                return;

            var button = reportButton;
            if (shownView == AdministrationView.Record)
                button = nextPhaseButton.IsInteractable() ? nextPhaseButton : replayButton;
            else if (shownView == AdministrationView.Hint || shownView == AdministrationView.Journal)
                button = closeButton.GetComponent<Button>();

            events.SetSelectedGameObject(button.gameObject);
        }

        private AdministrationGoal CurrentGoal()
        {
            if (run.IsDrawerOpen)
                return AdministrationGoal.ReadProtocol;
            if (run.IsOpeningDrawer)
                return AdministrationGoal.WaitForDrawer;
            if (run.IsChoosingConclusion)
                return AdministrationGoal.Explain;
            if (run.HasAllFiles)
                return AdministrationGoal.OrderFiles;
            if (run.FileCount == 0)
                return AdministrationGoal.FindFiles;
            if (run.HasFile(AdministrationFile.Meter) && run.HasFile(AdministrationFile.Report))
                return AdministrationGoal.FindDirective;

            return AdministrationGoal.FindPresentFiles;
        }

        public void ToggleJournal()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            RememberBoardSelection();
            run.ConsultJournal();
        }

        public void ShowHint()
        {
            if (PauseMenu.BlocksGameplayInput || nextHintButton == null)
                return;

            var step = caseData.GuidanceFor(CurrentGoal());
            RememberBoardSelection();
            if (step?.HasHints == true && run.TryShowHint())
                hints.Open(step);
        }

        public void RevealNextHint()
        {
            if (run.View != AdministrationView.Hint || PauseMenu.BlocksGameplayInput || !hints.RevealNext())
                return;

            heading.text = hints.Heading;
            body.text = hints.Current.HintAt(hints.Level);
            if (!hints.HasMore && EventSystem.current?.currentSelectedGameObject == nextHintButton.gameObject)
                EventSystem.current.SetSelectedGameObject(closeButton);
            nextHintButton.gameObject.SetActive(hints.HasMore);
        }

        private void RememberBoardSelection()
        {
            if (run.View == AdministrationView.Board)
                boardSelection = EventSystem.current?.currentSelectedGameObject;
        }

        private void ShowView(AdministrationView view)
        {
            var showingHint = view == AdministrationView.Hint;
            if (nextHintButton != null)
                nextHintButton.gameObject.SetActive(showingHint && hints.HasMore);
            overlay.SetActive(view != AdministrationView.None);
            if (view == AdministrationView.None)
            {
                var events = EventSystem.current;
                var selected = events?.currentSelectedGameObject;
                if (selected != null && selected.transform.IsChildOf(overlay.transform))
                    events.SetSelectedGameObject(null);
                boardSelection = null;
                return;
            }

            (heading.text, body.text) = view switch
            {
                AdministrationView.File => (caseData.Title(run.OpenFile), caseData.Body(run.OpenFile)),
                AdministrationView.Journal => (caseData.JournalTitle, Journal()),
                AdministrationView.Board => (caseData.BoardTitle, string.Empty),
                AdministrationView.Record => (caseData.RecordTitle, caseData.RecordBody),
                AdministrationView.Hint => (hints.Heading, hints.Current.HintAt(hints.Level)),
                _ => (caseData.OpeningTitle, caseData.OpeningBody)
            };

            var ordering = view == AdministrationView.Board;
            var showingRecord = view == AdministrationView.Record;
            body.enabled = !ordering;
            board.SetActive(ordering);
            closeButton.SetActive(!showingRecord && !ordering);
            resultButtons.SetActive(showingRecord);

            if (showingHint || view == AdministrationView.Journal)
                EventSystem.current?.SetSelectedGameObject(closeButton);
            else if (ordering && boardSelection != null)
            {
                EventSystem.current?.SetSelectedGameObject(boardSelection);
                boardSelection = null;
            }
        }

        private string Journal()
        {
            var journal = new StringBuilder();
            Append(AdministrationFile.Report);
            Append(AdministrationFile.Directive);
            Append(AdministrationFile.Meter);
            return journal.ToString();

            void Append(AdministrationFile file)
            {
                if (run.HasFile(file))
                    journal.AppendLine(caseData.Title(file)).AppendLine(caseData.Body(file)).AppendLine();
            }
        }

        private void UpdateBoard()
        {
            var choosingConclusion = run.IsChoosingConclusion;
            directiveButton.interactable = choosingConclusion || run.PlacedCount < 1;
            meterButton.interactable = choosingConclusion || run.PlacedCount < 2;
            UpdateBoardNavigation();

            if (choosingConclusion)
            {
                heading.text = caseData.ConclusionTitle;
                directiveTitle.text = caseData.ConclusionText(AdministrationConclusion.PlannedRemoval);
                meterTitle.text = caseData.ConclusionText(AdministrationConclusion.PowerFailure);
                reportTitle.text = caseData.ConclusionText(AdministrationConclusion.ReactiveOrder);
                boardStatus.text = run.IncorrectConclusion
                    ? "Essa conclusão entra em conflito com os documentos."
                    : "Escolha a conclusão que condiz com os três documentos.";
                return;
            }

            heading.text = caseData.BoardTitle;
            directiveTitle.text = caseData.Title(AdministrationFile.Directive);
            meterTitle.text = caseData.Title(AdministrationFile.Meter);
            reportTitle.text = caseData.Title(AdministrationFile.Report);
            boardStatus.text = run.IncorrectOrder
                ? "A ordem ficou incorreta. Reveja o conteúdo dos documentos."
                : $"Documentos na ordem  {run.PlacedCount}/3\nOrdene pelos acontecimentos descritos.";
        }

        private void UpdateBoardNavigation()
        {
            var reportNavigation = reportButton.navigation;
            reportNavigation.selectOnDown = directiveButton.interactable
                ? directiveButton
                : meterButton.interactable ? meterButton : boardBackButton;
            reportButton.navigation = reportNavigation;

            var meterNavigation = meterButton.navigation;
            meterNavigation.selectOnUp = directiveButton.interactable ? directiveButton : reportButton;
            meterButton.navigation = meterNavigation;

            var backNavigation = boardBackButton.navigation;
            backNavigation.selectOnUp = meterButton.interactable ? meterButton : reportButton;
            boardBackButton.navigation = backNavigation;
        }
    }
}
