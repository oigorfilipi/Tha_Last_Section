using UnityEngine;
using UnityEngine.EventSystems;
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
        [SerializeField] private string depotScene = "Deposito";
        [SerializeField] private Button depotButton;
        [SerializeField] private Text depotHint;
        [SerializeField] private string corridorScene = "CorredorServico";
        [SerializeField] private Button corridorButton;
        [SerializeField] private Text corridorHint;
        [SerializeField] private string screeningScene = "Sala2";
        [SerializeField] private Button screeningButton;
        [SerializeField] private Text screeningHint;
        [SerializeField] private string lobbyScene = "Saguao";
        [SerializeField] private Button lobbyButton;
        [SerializeField] private Text lobbyHint;
        [SerializeField] private string administrationScene = "Administracao";
        [SerializeField] private Button administrationButton;
        [SerializeField] private Text administrationHint;
        [SerializeField] private string archiveScene = "ArquivoFechado";
        [SerializeField] private Button archiveButton;
        [SerializeField] private Text archiveHint;
        [SerializeField] private string finaleScene = "UltimaSessao";
        [SerializeField] private Button finaleButton;
        [SerializeField] private Text finaleHint;
        [SerializeField] private Button continueCampaignButton;
        [SerializeField] private Text continueCampaignHint;

        private void Start()
        {
            ConfigureAccess(ticketOfficeButton, ticketOfficeHint, CampaignProgress.IsPhaseUnlocked(1));
            ConfigureAccess(maintenanceButton, maintenanceHint, CampaignProgress.IsPhaseUnlocked(2));
            ConfigureAccess(depotButton, depotHint, CampaignProgress.IsPhaseUnlocked(3));
            ConfigureAccess(corridorButton, corridorHint, CampaignProgress.IsPhaseUnlocked(4));
            ConfigureAccess(screeningButton, screeningHint, CampaignProgress.IsPhaseUnlocked(5));
            ConfigureAccess(lobbyButton, lobbyHint, CampaignProgress.IsPhaseUnlocked(6));
            ConfigureAccess(administrationButton, administrationHint, CampaignProgress.IsPhaseUnlocked(7));
            ConfigureAccess(archiveButton, archiveHint, CampaignProgress.IsPhaseUnlocked(8));
            ConfigureAccess(finaleButton, finaleHint, CampaignProgress.IsPhaseUnlocked(9));
            ConfigureContinueCampaign();
        }

        public void ContinueCampaign()
        {
            var (scene, _) = NextCampaignPhase();
            if (scene != null)
                SceneManager.LoadScene(scene);
        }

        private void ConfigureContinueCampaign()
        {
            if (continueCampaignButton == null)
                return;

            var (scene, title) = NextCampaignPhase();
            continueCampaignButton.interactable = scene != null;
            continueCampaignHint.text = title != null ? title + "\nDo início da fase" : "Campanha concluída";

            var events = EventSystem.current;
            if (scene != null && events != null)
            {
                events.firstSelectedGameObject = continueCampaignButton.gameObject;
                events.SetSelectedGameObject(continueCampaignButton.gameObject);
            }
        }

        private (string scene, string title) NextCampaignPhase()
        {
            var phases = new (string scene, string title)[]
            {
                (cinemaScene, "Cabine"),
                (ticketOfficeScene, "Bilheteria"),
                (maintenanceScene, "Manutenção"),
                (depotScene, "Depósito"),
                (corridorScene, "Corredor de Serviço"),
                (screeningScene, "Sala 2"),
                (lobbyScene, "Saguão"),
                (administrationScene, "Administração"),
                (archiveScene, "Arquivo Fechado"),
                (finaleScene, "A Última Sessão")
            };

            var index = CampaignProgress.FirstIncompletePhase;
            return index < phases.Length ? phases[index] : (null, null);
        }

        public void PlayCinema()
        {
            SceneManager.LoadScene(cinemaScene);
        }

        public void OpenTicketOffice()
        {
            if (CampaignProgress.IsPhaseUnlocked(1))
                SceneManager.LoadScene(ticketOfficeScene);
        }

        public void OpenMaintenance()
        {
            if (CampaignProgress.IsPhaseUnlocked(2))
                SceneManager.LoadScene(maintenanceScene);
        }

        public void OpenDepot()
        {
            if (CampaignProgress.IsPhaseUnlocked(3))
                SceneManager.LoadScene(depotScene);
        }

        public void OpenCorridor()
        {
            if (CampaignProgress.IsPhaseUnlocked(4))
                SceneManager.LoadScene(corridorScene);
        }

        public void OpenScreening()
        {
            if (CampaignProgress.IsPhaseUnlocked(5))
                SceneManager.LoadScene(screeningScene);
        }

        public void OpenLobby()
        {
            if (CampaignProgress.IsPhaseUnlocked(6))
                SceneManager.LoadScene(lobbyScene);
        }

        public void OpenAdministration()
        {
            if (CampaignProgress.IsPhaseUnlocked(7))
                SceneManager.LoadScene(administrationScene);
        }

        public void OpenArchive()
        {
            if (CampaignProgress.IsPhaseUnlocked(8))
                SceneManager.LoadScene(archiveScene);
        }

        public void OpenFinale()
        {
            if (CampaignProgress.IsPhaseUnlocked(9))
                SceneManager.LoadScene(finaleScene);
        }

        private static void ConfigureAccess(Button button, Text hint, bool unlocked)
        {
            if (button != null)
                button.interactable = unlocked;
            if (hint != null)
                hint.enabled = !unlocked;
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void OpenMenu()
        {
            SceneManager.LoadScene(menuScene);
        }
    }
}
