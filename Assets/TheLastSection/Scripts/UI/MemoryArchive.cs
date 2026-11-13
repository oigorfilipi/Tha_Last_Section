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
        [SerializeField] private ScreeningCase screeningCase;
        [SerializeField] private LobbyCase lobbyCase;
        [SerializeField] private AdministrationCase administrationCase;
        [SerializeField] private ArchiveCase archiveCase;
        [SerializeField] private FinaleCase finaleCase;
        [SerializeField] private RawImage picture;
        [SerializeField] private Text pictureCaption;
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text content;
        [SerializeField] private Text pageLabel;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private GameObject closeButton;

        private readonly List<(string Text, Texture Picture)> pages = new List<(string Text, Texture Picture)>();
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
            menuPanel.SetActive(false);
            overlay.SetActive(true);
            if (eventSystem != null)
                eventSystem.SetSelectedGameObject(closeButton);
        }

        public void Close()
        {
            if (!overlay.activeSelf)
                return;

            overlay.SetActive(false);
            menuPanel.SetActive(true);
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

                pages.Add((cabin, null));
            }

            if (TicketOfficeProgress.HasRecord)
                pages.Add((ticketOfficeCase.RecordTitle + "\n\n" + ticketOfficeCase.RecordBody, null));

            if (MaintenanceProgress.HasRecord)
                pages.Add((maintenanceCase.RecordTitle + "\n\n" + maintenanceCase.RecordBody, null));

            if (DepotProgress.HasRecord)
                pages.Add((depotCase.RecordTitle + "\n\n" + depotCase.RecordBody, null));

            if (CorridorProgress.HasRecord)
                pages.Add((corridorCase.RecordTitle + "\n\n" + corridorCase.RecordBody, null));

            if (ScreeningProgress.HasRecord)
                pages.Add((screeningCase.RecordTitle + "\n" + screeningCase.RecordBody, screeningCase.DeliveryImage));

            if (LobbyProgress.HasRecord)
                pages.Add((lobbyCase.RecordTitle + "\n\n" + lobbyCase.RecordBody, null));

            if (AdministrationProgress.HasRecord)
                pages.Add((administrationCase.RecordTitle + "\n\n" + administrationCase.RecordBody, null));

            if (ArchiveProgress.HasRecord)
                pages.Add((archiveCase.RecordTitle + "\n\n" + archiveCase.RecordBody, null));

            if (FinaleProgress.HasRecord)
                pages.Add((finaleCase.EndingTitle + "\n" + finaleCase.EndingBody, finaleCase.EndingImage));
        }

        private void ShowPage()
        {
            content.text = pages.Count == 0
                ? "Conclua a investigação da cabine para recuperar a primeira memória."
                : pages[page].Text;
            var illustration = pages.Count == 0 ? null : pages[page].Picture;
            content.enabled = illustration == null;
            picture.enabled = illustration != null;
            picture.texture = illustration;
            pictureCaption.enabled = illustration != null;
            pictureCaption.text = illustration != null ? pages[page].Text : string.Empty;
            pageLabel.text = pages.Count == 0 ? "0/0" : $"{page + 1}/{pages.Count}";
            var eventSystem = EventSystem.current;
            var selected = eventSystem != null ? eventSystem.currentSelectedGameObject : null;
            previousButton.interactable = page > 0;
            nextButton.interactable = page + 1 < pages.Count;

            if ((selected == previousButton.gameObject && !previousButton.interactable) ||
                (selected == nextButton.gameObject && !nextButton.interactable))
                eventSystem.SetSelectedGameObject(closeButton);
        }
    }
}
