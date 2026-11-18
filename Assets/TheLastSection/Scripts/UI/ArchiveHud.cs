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
        [SerializeField] private Text eraLabel;
        [SerializeField] private Text objectiveLabel;
        [SerializeField] private Text arrangementLabel;
        [SerializeField] private Text chartLabel;
        [SerializeField] private Text interactionLabel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text heading;
        [SerializeField] private Text body;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;
        [SerializeField] private Button nextPhaseButton;
        [SerializeField] private Button replayButton;

        private ArchiveView shownView;

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (keyboard.enterKey.wasPressedThisFrame)
                run.CloseDocument();
            if (keyboard.jKey.wasPressedThisFrame)
                run.ConsultChart();
        }

        private void LateUpdate()
        {
            eraLabel.text = run.InPast ? "PASSADO" : "PRESENTE";
            objectiveLabel.text = Objective();
            arrangementLabel.text = $"{NameAt(0)}  /  {NameAt(1)}  /  {NameAt(2)}";
            chartLabel.text = run.HasChart ? "[J] Consultar ficha de Helena" : "Ficha na bancada do passado";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.View == ArchiveView.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownView != run.View)
            {
                shownView = run.View;
                ShowView(shownView);
            }

            if (shownView == ArchiveView.Record && !PauseMenu.BlocksGameplayInput)
                RestoreResultFocus();
        }

        private void RestoreResultFocus()
        {
            var events = EventSystem.current;
            if (events == null)
                return;

            var selected = events.currentSelectedGameObject;
            if (selected != null && selected.activeInHierarchy && selected.transform.IsChildOf(resultButtons.transform) &&
                selected.GetComponent<Button>()?.IsInteractable() == true)
                return;

            var button = nextPhaseButton.IsInteractable() ? nextPhaseButton : replayButton;
            events.SetSelectedGameObject(button.gameObject);
        }

        private string NameAt(int index) => ArchiveCase.NameOf(run.MarkerAt(index));

        private string Objective()
        {
            if (run.IsOpen)
                return run.InPast ? "Volte ao presente para recolher o rolo B" : "Recolha o rolo B no compartimento aberto";
            if (run.IsOpening)
                return run.InPast ? "Volte ao presente para conferir o compartimento" : "Aguarde a abertura do compartimento";
            if (run.InPast)
            {
                if (!run.HasChart)
                    return "Leia a ficha na bancada à esquerda";
                return run.HasSelection ? "Escolha o destino. O mesmo porta-rolos cancela." : "Troque as posições e teste o leitor no presente";
            }

            if (!run.HasChart)
                return "Troque para o passado e procure a ficha";
            return run.ReaderRejected ? "O leitor recusou a ordem. Confira a ficha com J." : "Acione o leitor à esquerda do armário";
        }

        private void ShowView(ArchiveView view)
        {
            overlay.SetActive(view != ArchiveView.None);
            if (view == ArchiveView.None)
                return;

            (heading.text, body.text) = view switch
            {
                ArchiveView.Chart => (caseData.ChartTitle, caseData.ChartBody),
                ArchiveView.Record => (caseData.RecordTitle, caseData.RecordBody),
                _ => (caseData.OpeningTitle, caseData.OpeningBody)
            };

            var showingRecord = view == ArchiveView.Record;
            closeButton.SetActive(!showingRecord);
            resultButtons.SetActive(showingRecord);
        }
    }
}
