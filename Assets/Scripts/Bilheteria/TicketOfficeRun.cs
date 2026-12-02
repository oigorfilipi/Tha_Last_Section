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
        Record,
        Hint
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
        [SerializeField] private Transform recordDisplay;

        private DrawerPosition? selectedDrawer;

        public bool HasTicket { get; private set; }
        public bool HasMap { get; private set; }
        public bool HasRequiredClues => HasTicket && HasMap;
        public bool IsDrawerOpen => selectedDrawer.HasValue && record.activeSelf;
        public bool IsOpeningDrawer => selectedDrawer.HasValue && !IsDrawerOpen;
        public bool TriedWrongDrawer { get; private set; }
        public bool IsComplete { get; private set; }
        public TicketOfficeDocument Document { get; private set; }

        private void Awake()
        {
            record.SetActive(false);
            if (recordDisplay != null)
                recordDisplay.gameObject.SetActive(false);
        }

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
                case TicketOfficeDocument.Record when IsDrawerOpen && record.activeInHierarchy:
                    IsComplete = true;
                    TicketOfficeProgress.RecordDiscovery();
                    PuzzleAchievementAttempt.Completed();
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

        internal bool TryShowHint()
        {
            if (Document != TicketOfficeDocument.None || IsComplete)
                return false;

            Present(TicketOfficeDocument.Hint);
            return true;
        }

        public void CloseDocument()
        {
            if (Document == TicketOfficeDocument.None || IsComplete)
                return;

            Present(TicketOfficeDocument.None);
        }

        internal bool IsDrawerSelected(DrawerPosition drawer) => selectedDrawer == drawer;

        public bool TryOpenDrawer(DrawerPosition drawer)
        {
            if (Document != TicketOfficeDocument.None || !HasRequiredClues || selectedDrawer.HasValue)
                return false;

            TriedWrongDrawer = drawer != caseData.Solution;
            if (TriedWrongDrawer)
                return false;

            selectedDrawer = drawer;
            return true;
        }

        internal void AttachRecord(DrawerPosition drawer, Transform leaf)
        {
            if (drawer == caseData.Solution && recordDisplay != null && recordDisplay.parent != leaf)
                recordDisplay.SetParent(leaf, false);
        }

        internal void RevealRecord(DrawerPosition drawer)
        {
            if (!IsOpeningDrawer || !IsDrawerSelected(drawer))
                return;

            if (recordDisplay != null)
                recordDisplay.gameObject.SetActive(true);
            record.SetActive(true);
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
