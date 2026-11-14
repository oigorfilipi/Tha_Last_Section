using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class MainMenuCredits : MonoBehaviour
    {
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private GameObject creditsPanel;
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button backButton;

        private void Update()
        {
            if (!creditsPanel.activeSelf)
                return;

            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                Close();
                return;
            }

            var events = EventSystem.current;
            if (events != null && events.currentSelectedGameObject == null)
                events.SetSelectedGameObject(backButton.gameObject);
        }

        public void Open()
        {
            if (!menuPanel.activeSelf)
                return;

            menuPanel.SetActive(false);
            creditsPanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(backButton.gameObject);
        }

        public void Close()
        {
            if (!creditsPanel.activeSelf)
                return;

            creditsPanel.SetActive(false);
            menuPanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(creditsButton.gameObject);
        }
    }
}
