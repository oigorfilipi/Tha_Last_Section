using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class NewGameMenu : MonoBehaviour
    {
        [SerializeField] private SceneFlow sceneFlow;
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private GameObject confirmationPanel;
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button cancelButton;

        private void Update()
        {
            if (!confirmationPanel.activeSelf)
                return;

            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                Cancel();
                return;
            }

            var events = EventSystem.current;
            if (events != null && events.currentSelectedGameObject == null)
                events.SetSelectedGameObject(cancelButton.gameObject);
        }

        public void Open()
        {
            if (!menuPanel.activeSelf)
                return;

            menuPanel.SetActive(false);
            confirmationPanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(cancelButton.gameObject);
        }

        public void Cancel()
        {
            if (!confirmationPanel.activeSelf)
                return;

            confirmationPanel.SetActive(false);
            menuPanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(newGameButton.gameObject);
        }

        public void Confirm()
        {
            if (!confirmationPanel.activeSelf)
                return;

            confirmationPanel.SetActive(false);
            CampaignProgress.Reset();
            sceneFlow.PlayCinema();
        }
    }
}
