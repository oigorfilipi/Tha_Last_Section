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
        [SerializeField] private Button continueButton;
        [SerializeField] private SceneFlow sceneFlow;

        private static int resumeFrame = -1;
        private bool ownsPause;
        private float previousTimeScale;
        private bool previousAudioPause;
        private CursorLockMode previousCursorLock;
        private bool previousCursorVisibility;
        private GameObject previousSelection;

        public static bool IsPaused { get; private set; }
        public static bool BlocksGameplayInput => IsPaused || Time.frameCount == resumeFrame;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetState()
        {
            IsPaused = false;
            resumeFrame = -1;
        }

        private void Update()
        {
            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                if (ownsPause)
                    Resume();
                else if (!IsPaused)
                    Pause();

                return;
            }

            var events = EventSystem.current;
            if (ownsPause && events != null && events.currentSelectedGameObject == null)
                events.SetSelectedGameObject(continueButton.gameObject);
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

        public void ReturnToMenu()
        {
            if (!ownsPause)
                return;

            EndPause();
            sceneFlow.OpenMenu();
        }

        private void OnDisable()
        {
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
        }
    }
}
