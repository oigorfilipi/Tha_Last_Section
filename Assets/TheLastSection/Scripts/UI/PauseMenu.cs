using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    [DefaultExecutionOrder(-100)]
    public sealed class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private GameObject pausePage;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button returnButton;
        [SerializeField] private GameObject returnConfirmation;
        [SerializeField] private Button cancelReturnButton;
        [SerializeField] private DisplaySettingsMenu settings;
        [SerializeField] private SceneFlow sceneFlow;

        private static int resumeFrame = -1;
        private bool ownsPause;
        private float previousTimeScale;
        private bool previousAudioPause;
        private CursorLockMode previousCursorLock;
        private bool previousCursorVisibility;
        private GameObject previousSelection;

        public static bool IsPaused { get; private set; }
        public static bool BlocksGameplayInput => BlocksOptionalInput || PlayerOptionalActions.HoldsInput;
        internal static bool BlocksOptionalInput => IsPaused || Time.frameCount == resumeFrame;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetState()
        {
            IsPaused = false;
            resumeFrame = -1;
        }

        private void OnEnable()
        {
            settings.BackRequested += CloseSettings;
        }

        private void Update()
        {
            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                if (ownsPause && returnConfirmation.activeSelf)
                    CancelReturnToMenu();
                else if (ownsPause && settings.gameObject.activeSelf)
                    CloseSettings();
                else if (ownsPause)
                    Resume();
                else if (!IsPaused)
                    Pause();

                return;
            }

            var events = EventSystem.current;
            if (ownsPause && events != null && events.currentSelectedGameObject == null)
                events.SetSelectedGameObject(CurrentFirstSelection());
        }

        private GameObject CurrentFirstSelection()
        {
            if (returnConfirmation.activeSelf)
                return cancelReturnButton.gameObject;
            if (settings.gameObject.activeSelf)
                return settings.FirstSelection;
            return continueButton.gameObject;
        }

        private void Pause()
        {
            var events = EventSystem.current;
            previousSelection = events != null ? events.currentSelectedGameObject : null;
            previousTimeScale = Time.timeScale;
            previousAudioPause = AudioListener.pause;
            previousCursorLock = Cursor.lockState;
            previousCursorVisibility = Cursor.visible;

            ownsPause = true;
            IsPaused = true;
            Time.timeScale = 0f;
            AudioListener.pause = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            panel.SetActive(true);
            if (events != null)
                events.SetSelectedGameObject(continueButton.gameObject);
        }

        public void OpenSettings()
        {
            if (!ownsPause || !pausePage.activeSelf)
                return;

            pausePage.SetActive(false);
            settings.gameObject.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(settings.FirstSelection);
        }

        private void CloseSettings()
        {
            if (!ownsPause || !settings.gameObject.activeSelf)
                return;

            settings.gameObject.SetActive(false);
            pausePage.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(settingsButton.gameObject);
        }

        public void Resume()
        {
            if (!ownsPause)
                return;

            EndPause();
            Cursor.lockState = previousCursorLock;
            Cursor.visible = previousCursorVisibility;

            var events = EventSystem.current;
            if (events != null)
                events.SetSelectedGameObject(previousSelection != null && previousSelection.activeInHierarchy
                    ? previousSelection : null);
        }

        public void OpenReturnConfirmation()
        {
            if (!ownsPause || !pausePage.activeSelf)
                return;

            pausePage.SetActive(false);
            returnConfirmation.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(cancelReturnButton.gameObject);
        }

        public void CancelReturnToMenu()
        {
            if (!ownsPause || !returnConfirmation.activeSelf)
                return;

            returnConfirmation.SetActive(false);
            pausePage.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(returnButton.gameObject);
        }

        public void ReturnToMenu()
        {
            if (!ownsPause || !returnConfirmation.activeSelf)
                return;

            EndPause();
            sceneFlow.OpenMenu();
        }

        private void OnDisable()
        {
            settings.BackRequested -= CloseSettings;
            Resume();
        }

        private void EndPause()
        {
            ownsPause = false;
            IsPaused = false;
            resumeFrame = Time.frameCount;
            Time.timeScale = previousTimeScale;
            AudioListener.pause = previousAudioPause;
            panel.SetActive(false);
            settings.gameObject.SetActive(false);
            returnConfirmation.SetActive(false);
            pausePage.SetActive(true);
        }
    }
}
