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

        private void Start()
        {
            if (ticketOfficeButton == null)
                return;

            var unlocked = PhaseOneProgress.HasMemory;
            ticketOfficeButton.interactable = unlocked;
            if (ticketOfficeHint != null)
                ticketOfficeHint.enabled = !unlocked;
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

        public void OpenMenu()
        {
            SceneManager.LoadScene(menuScene);
        }
    }
}
