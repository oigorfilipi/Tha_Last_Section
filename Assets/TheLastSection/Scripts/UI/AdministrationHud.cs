using System.Text;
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
        [SerializeField] private Text eraLabel;
        [SerializeField] private Text objectiveLabel;
        [SerializeField] private Text fileCountLabel;
        [SerializeField] private Text interactionLabel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text heading;
        [SerializeField] private Text body;
        [SerializeField] private GameObject board;
        [SerializeField] private Text boardStatus;
        [SerializeField] private Button directiveButton;
        [SerializeField] private Button meterButton;
        [SerializeField] private Button reportButton;
        [SerializeField] private Text directiveTitle;
        [SerializeField] private Text meterTitle;
        [SerializeField] private Text reportTitle;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;
        [SerializeField] private Button nextPhaseButton;
        [SerializeField] private Button replayButton;

        private AdministrationView shownView;

        private void Awake()
        {
            directiveTitle.text = caseData.Title(AdministrationFile.Directive);
            meterTitle.text = caseData.Title(AdministrationFile.Meter);
            reportTitle.text = caseData.Title(AdministrationFile.Report);
        }

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (keyboard.enterKey.wasPressedThisFrame && run.View != AdministrationView.Board)
                run.CloseDocument();
            if (keyboard.jKey.wasPressedThisFrame)
                run.ConsultJournal();
        }

        private void LateUpdate()
        {
            eraLabel.text = run.InPast ? "PASSADO" : "PRESENTE";
            objectiveLabel.text = Objective();
            fileCountLabel.text = $"Documentos consultados  {run.FileCount}/3";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.View == AdministrationView.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownView != run.View)
            {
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

            events.SetSelectedGameObject(button.gameObject);
        }

        private string Objective()
        {
            if (run.InPast)
                return run.HasFile(AdministrationFile.Directive) ? "Volte ao presente com a ordem de recolhimento" : "Procure a ordem na mesa do escritório";
            if (!run.HasFile(AdministrationFile.Meter) || !run.HasFile(AdministrationFile.Report))
                return "Leia o controle da rede e o relatório de encerramento";
            if (!run.HasFile(AdministrationFile.Directive))
                return "Troque para o passado e procure a ordem de recolhimento";
            if (run.IsOpeningDrawer)
                return "Aguarde a abertura da gaveta";
            return run.IsDrawerOpen ? "Leia a cópia do protocolo na gaveta" : "Ordene os documentos no quadro ao fundo";
        }

        private void ShowView(AdministrationView view)
        {
            overlay.SetActive(view != AdministrationView.None);
            if (view == AdministrationView.None)
            {
                var events = EventSystem.current;
                var selected = events?.currentSelectedGameObject;
                if (selected != null && selected.transform.IsChildOf(overlay.transform))
                    events.SetSelectedGameObject(null);
                return;
            }

            (heading.text, body.text) = view switch
            {
                AdministrationView.File => (caseData.Title(run.OpenFile), caseData.Body(run.OpenFile)),
                AdministrationView.Journal => (caseData.JournalTitle, Journal()),
                AdministrationView.Board => (caseData.BoardTitle, string.Empty),
                AdministrationView.Record => (caseData.RecordTitle, caseData.RecordBody),
                _ => (caseData.OpeningTitle, caseData.OpeningBody)
            };

            var ordering = view == AdministrationView.Board;
            var showingRecord = view == AdministrationView.Record;
            body.enabled = !ordering;
            board.SetActive(ordering);
            closeButton.SetActive(!showingRecord && !ordering);
            resultButtons.SetActive(showingRecord);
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
            directiveButton.interactable = run.PlacedCount < 1;
            meterButton.interactable = run.PlacedCount < 2;
            reportButton.interactable = run.PlacedCount < 3;
            boardStatus.text = run.IncorrectOrder
                ? "A ordem ficou incorreta. Confira os horários e comece de novo."
                : $"Documentos na ordem  {run.PlacedCount}/3\nSelecione do mais antigo ao mais recente.";
        }
    }
}
