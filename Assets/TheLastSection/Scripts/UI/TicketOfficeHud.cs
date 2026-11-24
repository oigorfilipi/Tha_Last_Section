using UnityEngine;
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
        [SerializeField] private Text eraLabel;
        [SerializeField] private Text objectiveLabel;
        [SerializeField] private Text clueLabel;
        [SerializeField] private Text interactionLabel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text heading;
        [SerializeField] private Text body;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;

        private TicketOfficeDocument shownDocument;

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (keyboard.enterKey.wasPressedThisFrame)
                run.CloseDocument();

            if (!keyboard.jKey.wasPressedThisFrame)
                return;

            if (run.Document == TicketOfficeDocument.Notes)
                run.CloseDocument();
            else
                run.ShowNotes();
        }

        private void LateUpdate()
        {
            var inPast = projector.CurrentEra == CinemaEra.Past;
            eraLabel.text = inPast ? "PASSADO" : "PRESENTE";
            objectiveLabel.text = Objective(inPast);
            var found = (run.HasTicket ? 1 : 0) + (run.HasMap ? 1 : 0);
            clueLabel.text = found > 0 ? $"Pistas  {found}/2   [J] Consultar" : "Pistas  0/2";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.Document == TicketOfficeDocument.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownDocument == run.Document)
                return;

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

            (heading.text, body.text) = document switch
            {
                TicketOfficeDocument.Opening => (caseData.OpeningTitle, caseData.OpeningBody),
                TicketOfficeDocument.Ticket => (caseData.TicketTitle, caseData.TicketBody),
                TicketOfficeDocument.Map => (caseData.MapTitle, caseData.MapBody),
                TicketOfficeDocument.Record => (caseData.RecordTitle, caseData.RecordBody),
                _ => ("Pistas da bilheteria", Notes())
            };
            closeButton.SetActive(!run.IsComplete);
            resultButtons.SetActive(run.IsComplete);
            overlay.SetActive(true);
        }

        private string Notes()
        {
            var ticket = run.HasTicket ? caseData.TicketTitle + "\n" + caseData.TicketBody : "Canhoto pendente.";
            var map = run.HasMap ? caseData.MapTitle + "\n" + caseData.MapBody : "Mapa de assentos pendente.";
            return ticket + "\n\n" + map;
        }

        private string Objective(bool inPast)
        {
            if (!run.HasTicket)
                return inPast ? "Volte ao presente e procure o canhoto" : "Examine o canhoto no balcão esquerdo";

            if (!run.HasMap)
                return inPast ? "Leia o mapa de assentos à direita" : "Vá ao passado para encontrar o mapa de assentos";

            if (inPast)
                return "Volte ao presente para conferir as gavetas";

            if (run.IsOpeningDrawer)
                return "Aguarde a gaveta abrir";

            if (run.IsDrawerOpen)
                return "Leia o registro revelado na gaveta";

            if (run.TriedWrongDrawer)
                return "Gaveta incorreta. Consulte as pistas com [J].";

            return "Use o canhoto e o mapa para escolher uma gaveta";
        }
    }
}
