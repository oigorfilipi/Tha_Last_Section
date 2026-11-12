using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class MemoryArchive : MonoBehaviour
    {
        [SerializeField] private CinemaMemory memory;
        [SerializeField] private TicketOfficeCase ticketOfficeCase;
        [SerializeField] private MaintenanceCase maintenanceCase;
        [SerializeField] private DepotCase depotCase;
        [SerializeField] private CorridorCase corridorCase;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text content;
        [SerializeField] private Text pageLabel;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private GameObject closeButton;

        private readonly List<string> pages = new List<string>();
        private GameObject previousSelection;
        private int page;

        public void Open()
        {
            if (overlay.activeSelf)
                return;

            LoadPages();
            page = 0;
            ShowPage();
            var eventSystem = EventSystem.current;
            previousSelection = eventSystem != null ? eventSystem.currentSelectedGameObject : null;
            overlay.SetActive(true);
            if (eventSystem != null)
                eventSystem.SetSelectedGameObject(closeButton);
        }

        public void Close()
        {
            overlay.SetActive(false);
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(previousSelection);
        }

        public void PreviousPage()
        {
            if (page <= 0)
                return;

            page--;
            ShowPage();
        }

        public void NextPage()
        {
            if (page + 1 >= pages.Count)
                return;

            page++;
            ShowPage();
        }

        private void LoadPages()
        {
            pages.Clear();
            if (PhaseOneProgress.HasMemory)
            {
                var cabin = memory.Title + "\n\n" + memory.Body;
                if (PhaseOneProgress.HasIncident)
                    cabin += "\n\n" + memory.IncidentTitle + "\n" + memory.IncidentBody;

                pages.Add(cabin);
            }

            if (TicketOfficeProgress.HasRecord)
                pages.Add(ticketOfficeCase.RecordTitle + "\n\n" + ticketOfficeCase.RecordBody);

            if (MaintenanceProgress.HasRecord)
                pages.Add(maintenanceCase.RecordTitle + "\n\n" + maintenanceCase.RecordBody);

            if (DepotProgress.HasRecord)
                pages.Add(depotCase.RecordTitle + "\n\n" + depotCase.RecordBody);

            if (CorridorProgress.HasRecord)
                pages.Add(corridorCase.RecordTitle + "\n\n" + corridorCase.RecordBody);
        }

        private void ShowPage()
        {
            content.text = pages.Count == 0
                ? "Conclua a investigação da cabine para recuperar a primeira memória."
                : pages[page];
            pageLabel.text = pages.Count == 0 ? "0/0" : $"{page + 1}/{pages.Count}";
            previousButton.interactable = page > 0;
            nextButton.interactable = page + 1 < pages.Count;
        }
    }
}
