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
            ConfigureAccess(ticketOfficeButton, ticketOfficeHint, PhaseOneProgress.HasMemory);
            ConfigureAccess(maintenanceButton, maintenanceHint, TicketOfficeProgress.HasRecord);
            ConfigureAccess(depotButton, depotHint, MaintenanceProgress.HasRecord);
            ConfigureAccess(corridorButton, corridorHint, DepotProgress.HasRecord);
            ConfigureAccess(screeningButton, screeningHint, CorridorProgress.HasRecord);
            ConfigureAccess(lobbyButton, lobbyHint, ScreeningProgress.HasRecord);
            ConfigureAccess(administrationButton, administrationHint, LobbyProgress.HasRecord);
            ConfigureAccess(archiveButton, archiveHint, AdministrationProgress.HasRecord);
            ConfigureAccess(finaleButton, finaleHint, ArchiveProgress.HasRecord);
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
            continueCampaignHint.text = title ?? "Campanha concluída";

            var events = EventSystem.current;
            if (scene != null && events != null)
            {
                events.firstSelectedGameObject = continueCampaignButton.gameObject;
                events.SetSelectedGameObject(continueCampaignButton.gameObject);
            }
        }

        private (string scene, string title) NextCampaignPhase()
        {
            var phases = new (string scene, string title, bool completed)[]
            {
                (cinemaScene, "Cabine", PhaseOneProgress.HasMemory),
                (ticketOfficeScene, "Bilheteria", TicketOfficeProgress.HasRecord),
                (maintenanceScene, "Manutenção", MaintenanceProgress.HasRecord),
                (depotScene, "Depósito", DepotProgress.HasRecord),
                (corridorScene, "Corredor de Serviço", CorridorProgress.HasRecord),
                (screeningScene, "Sala 2", ScreeningProgress.HasRecord),
                (lobbyScene, "Saguão", LobbyProgress.HasRecord),
                (administrationScene, "Administração", AdministrationProgress.HasRecord),
                (archiveScene, "Arquivo Fechado", ArchiveProgress.HasRecord),
                (finaleScene, "A Última Sessão", FinaleProgress.HasRecord)
            };

            foreach (var phase in phases)
                if (!phase.completed)
                    return (phase.scene, phase.title);

            return (null, null);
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

        public void OpenDepot()
        {
            if (MaintenanceProgress.HasRecord)
                SceneManager.LoadScene(depotScene);
        }

        public void OpenCorridor()
        {
            if (DepotProgress.HasRecord)
                SceneManager.LoadScene(corridorScene);
        }

        public void OpenScreening()
        {
            if (CorridorProgress.HasRecord)
                SceneManager.LoadScene(screeningScene);
        }

        public void OpenLobby()
        {
            if (ScreeningProgress.HasRecord)
                SceneManager.LoadScene(lobbyScene);
        }

        public void OpenAdministration()
        {
            if (LobbyProgress.HasRecord)
                SceneManager.LoadScene(administrationScene);
        }

        public void OpenArchive()
        {
            if (AdministrationProgress.HasRecord)
                SceneManager.LoadScene(archiveScene);
        }

        public void OpenFinale()
        {
            if (ArchiveProgress.HasRecord)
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
