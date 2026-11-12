using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class SceneFlow : MonoBehaviour
    {
        [SerializeField] private string menuScene = "MenuPrincipal";
        [SerializeField] private string cinemaScene = "CinemaPrototipo";
        [SerializeField] private string ticketOfficeScene = "Bilheteria";
        [SerializeField] private Button ticketOfficeButton;
        [SerializeField] private Text ticketOfficeHint;
        [SerializeField] private string maintenanceScene = "Manutencao";
        [SerializeField] private Button maintenanceButton;
        [SerializeField] private Text maintenanceHint;

        private void Start()
        {
            ConfigureAccess(ticketOfficeButton, ticketOfficeHint, PhaseOneProgress.HasMemory);
            ConfigureAccess(maintenanceButton, maintenanceHint, TicketOfficeProgress.HasRecord);
        }

        public void PlayCinema()
        {
            SceneManager.LoadScene(cinemaScene);
        }

        public void OpenTicketOffice()
        {
            if (PhaseOneProgress.HasMemory)
                SceneManager.LoadScene(ticketOfficeScene);
        }

        public void OpenMaintenance()
        {
            if (TicketOfficeProgress.HasRecord)
                SceneManager.LoadScene(maintenanceScene);
        }

        private static void ConfigureAccess(Button button, Text hint, bool unlocked)
        {
            if (button != null)
                button.interactable = unlocked;
            if (hint != null)
                hint.enabled = !unlocked;
        }

        public void OpenMenu()
        {
            SceneManager.LoadScene(menuScene);
        }
    }
}
