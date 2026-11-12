using UnityEngine;

namespace TheLastSection
{
    public enum TicketOfficeDocument
    {
        None,
        Opening,
        Ticket,
        Map,
        Notes,
        Record
    }

    public enum DrawerPosition
    {
        Left,
        Center,
        Right
    }

    public sealed class TicketOfficeRun : MonoBehaviour
    {
        [SerializeField] private TicketOfficeCase caseData;
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private GameObject record;

        public bool HasTicket { get; private set; }
        public bool HasMap { get; private set; }
        public bool IsDrawerOpen { get; private set; }
        public bool TriedWrongDrawer { get; private set; }
        public bool IsComplete { get; private set; }
        public TicketOfficeDocument Document { get; private set; }

        private void Start()
        {
            Present(TicketOfficeDocument.Opening);
        }

        public void Read(TicketOfficeDocument document)
        {
            if (Document != TicketOfficeDocument.None || IsComplete)
                return;

            switch (document)
            {
                case TicketOfficeDocument.Ticket:
                    HasTicket = true;
                    break;
                case TicketOfficeDocument.Map:
                    HasMap = true;
                    break;
                case TicketOfficeDocument.Record when IsDrawerOpen:
                    IsComplete = true;
                    TicketOfficeProgress.RecordDiscovery();
                    break;
                default:
                    return;
            }

            Present(document);
        }

        public void ShowNotes()
        {
            if (Document == TicketOfficeDocument.None && (HasTicket || HasMap))
                Present(TicketOfficeDocument.Notes);
        }

        public void CloseDocument()
        {
            if (Document == TicketOfficeDocument.None || IsComplete)
                return;

            Present(TicketOfficeDocument.None);
        }

        public bool TryOpenDrawer(DrawerPosition drawer)
        {
            if (Document != TicketOfficeDocument.None || !HasTicket || !HasMap || IsDrawerOpen)
                return false;

            TriedWrongDrawer = drawer != caseData.Solution;
            if (TriedWrongDrawer)
                return false;

            IsDrawerOpen = true;
            record.SetActive(true);
            return true;
        }

        private void Present(TicketOfficeDocument document)
        {
            Document = document;
            var playing = document == TicketOfficeDocument.None;
            playerInteraction.enabled = playing;
            playerController.enabled = playing;
            Cursor.lockState = playing ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !playing;
        }
    }
}
