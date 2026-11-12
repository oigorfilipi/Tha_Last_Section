using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class MemoryArchive : MonoBehaviour
    {
        [SerializeField] private CinemaMemory memory;
        [SerializeField] private TicketOfficeCase ticketOfficeCase;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text content;
        [SerializeField] private GameObject closeButton;

        private GameObject previousSelection;

        public void Open()
        {
            if (overlay.activeSelf)
                return;

            content.text = ArchiveText();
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

        private string ArchiveText()
        {
            if (!PhaseOneProgress.HasMemory)
                return "Conclua a investigação da cabine para recuperar a primeira memória.";

            var entry = memory.Title + "\n\n" + memory.Body;
            if (PhaseOneProgress.HasIncident)
                entry += "\n\n" + memory.IncidentTitle + "\n" + memory.IncidentBody;

            if (TicketOfficeProgress.HasRecord)
                entry += "\n\n" + ticketOfficeCase.RecordTitle + "\n" + ticketOfficeCase.RecordBody;

            return entry;
        }
    }
}
