using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace TheLastSection
{
    public sealed class SceneFlow : MonoBehaviour
    {
        [SerializeField] private string menuScene = "Menu Principal";
        [SerializeField] private string cinemaScene = "Cabine";
        [SerializeField] private string ticketOfficeScene = "Bilheteria";
        [SerializeField] private Button ticketOfficeButton;
        [SerializeField] private TMP_Text ticketOfficeHint;
        [SerializeField] private string maintenanceScene = "Manutenção";
        [SerializeField] private Button maintenanceButton;
        [SerializeField] private TMP_Text maintenanceHint;
        [SerializeField] private string depotScene = "Depósito";
        [SerializeField] private Button depotButton;
        [SerializeField] private TMP_Text depotHint;
        [SerializeField] private string corridorScene = "Corredor de Serviço";
        [SerializeField] private Button corridorButton;
        [SerializeField] private TMP_Text corridorHint;
        [SerializeField] private string screeningScene = "Sala 2";
        [SerializeField] private Button screeningButton;
        [SerializeField] private TMP_Text screeningHint;
        [SerializeField] private string lobbyScene = "Saguão";
        [SerializeField] private Button lobbyButton;
        [SerializeField] private TMP_Text lobbyHint;
        [SerializeField] private string administrationScene = "Administração";
        [SerializeField] private Button administrationButton;
        [SerializeField] private TMP_Text administrationHint;
        [SerializeField] private string archiveScene = "Arquivo Fechado";
        [SerializeField] private Button archiveButton;
        [SerializeField] private TMP_Text archiveHint;
        [SerializeField] private string finaleScene = "A Última Sessão";
        [SerializeField] private Button finaleButton;
        [SerializeField] private TMP_Text finaleHint;
        [SerializeField] private Button continueCampaignButton;
        [SerializeField] private TMP_Text continueCampaignHint;

        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button phaseSelectionButton;
        [SerializeField] private Button campaignAdvanceButton;
        [SerializeField] private PlayableDirector chapterDissolve;

        private bool isLoadingScene;

        private void Start()
        {
            if (mainMenuPanel != null)
                AchievementCatalog.SyncCampaign();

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

            if (campaignAdvanceButton != null)
            {
                var phaseIndex = CurrentPhaseIndex(CampaignPhases());
                campaignAdvanceButton.interactable = CampaignProgress.IsPhaseUnlocked(phaseIndex);
                campaignAdvanceButton.onClick.AddListener(AdvanceCampaign);
            }
        }

        private void Update()
        {
            var events = EventSystem.current;
            if (mainMenuPanel != null && mainMenuPanel.activeInHierarchy &&
                events != null && events.currentSelectedGameObject == null)
                events.SetSelectedGameObject((continueCampaignButton.interactable
                    ? continueCampaignButton : phaseSelectionButton).gameObject);
        }

        internal bool StartNewCampaign() => LoadSceneOnce(cinemaScene, () =>
        {
            CampaignProgress.Reset();
            CabinOpening.Request();
        });

        public void ContinueCampaign()
        {
            var (scene, _) = NextCampaignPhase();
            if (scene != null)
                LoadSceneOnce(scene);
        }

        private void ConfigureContinueCampaign()
        {
            if (continueCampaignButton == null)
                return;

            var (scene, title) = NextCampaignPhase();
            continueCampaignButton.interactable = scene != null;
            var navigation = newGameButton.navigation;
            navigation.selectOnUp = scene != null ? continueCampaignButton : null;
            newGameButton.navigation = navigation;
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
            var phases = CampaignPhases();
            var index = CampaignProgress.FirstIncompletePhase;
            return index < phases.Length ? phases[index] : (null, null);
        }

        private (string scene, string title)[] CampaignPhases() =>
            new (string scene, string title)[]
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

        private static int CurrentPhaseIndex((string scene, string title)[] phases)
        {
            var currentScene = SceneManager.GetActiveScene().name;
            return Array.FindIndex(phases, phase => phase.scene == currentScene);
        }

        private void AdvanceCampaign()
        {
            var phases = CampaignPhases();
            var currentIndex = CurrentPhaseIndex(phases);
            var nextIndex = currentIndex + 1;

            // The next phase is unlocked only after the campaign is complete through this scene.
            if (currentIndex >= 0 && nextIndex < phases.Length && CampaignProgress.IsPhaseUnlocked(nextIndex))
                LoadSceneOnce(phases[nextIndex].scene, dissolve: true);
        }

        public void ReplayPhase()
        {
            LoadSceneOnce(SceneManager.GetActiveScene().name);
        }

        public void PlayCinema()
        {
            LoadSceneOnce(cinemaScene);
        }

        public void OpenTicketOffice()
        {
            if (CampaignProgress.IsPhaseUnlocked(1))
                LoadSceneOnce(ticketOfficeScene);
        }

        public void OpenMaintenance()
        {
            if (CampaignProgress.IsPhaseUnlocked(2))
                LoadSceneOnce(maintenanceScene);
        }

        public void OpenDepot()
        {
            if (CampaignProgress.IsPhaseUnlocked(3))
                LoadSceneOnce(depotScene);
        }

        public void OpenCorridor()
        {
            if (CampaignProgress.IsPhaseUnlocked(4))
                LoadSceneOnce(corridorScene);
        }

        public void OpenScreening()
        {
            if (CampaignProgress.IsPhaseUnlocked(5))
                LoadSceneOnce(screeningScene);
        }

        public void OpenLobby()
        {
            if (CampaignProgress.IsPhaseUnlocked(6))
                LoadSceneOnce(lobbyScene);
        }

        public void OpenAdministration()
        {
            if (CampaignProgress.IsPhaseUnlocked(7))
                LoadSceneOnce(administrationScene);
        }

        public void OpenArchive()
        {
            if (CampaignProgress.IsPhaseUnlocked(8))
                LoadSceneOnce(archiveScene);
        }

        public void OpenFinale()
        {
            if (CampaignProgress.IsPhaseUnlocked(9))
                LoadSceneOnce(finaleScene);
        }

        private static void ConfigureAccess(Button button, TMP_Text hint, bool unlocked)
        {
            if (button != null)
                button.interactable = unlocked;
            if (hint != null)
                hint.enabled = !unlocked;
        }

        private bool LoadSceneOnce(string scene, Action beforeLoad = null, bool dissolve = false)
        {
            if (isLoadingScene)
                return false;

            if (!Application.CanStreamedLevelBeLoaded(scene))
            {
                Debug.LogError($"Cena fora do perfil de build: {scene}", this);
                return false;
            }

            isLoadingScene = true;
            beforeLoad?.Invoke();
            if (dissolve && chapterDissolve != null)
                StartCoroutine(DissolveTo(scene));
            else
                SceneManager.LoadScene(scene);
            return true;
        }

        private IEnumerator DissolveTo(string scene)
        {
            var transition = Instantiate(chapterDissolve);
            transition.Play();
            transition.Evaluate();
            while (transition.state == PlayState.Playing && transition.time < transition.duration - .001d)
                yield return null;
            yield return null;
            SceneManager.LoadScene(scene);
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
            LoadSceneOnce(menuScene);
        }
    }
}
