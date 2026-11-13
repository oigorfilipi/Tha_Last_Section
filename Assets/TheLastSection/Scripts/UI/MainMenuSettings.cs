using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class MainMenuSettings : MonoBehaviour
    {
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private DisplaySettingsMenu settings;
        [SerializeField] private Button settingsButton;

        private void OnEnable()
        {
            settings.BackRequested += Close;
        }

        private void OnDisable()
        {
            settings.BackRequested -= Close;
        }

        private void Update()
        {
            if (!settings.gameObject.activeSelf)
                return;

            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                Close();
                return;
            }

            var events = EventSystem.current;
            if (events != null && events.currentSelectedGameObject == null)
                events.SetSelectedGameObject(settings.FirstSelection);
        }

        public void Open()
        {
            if (!menuPanel.activeSelf)
                return;

            menuPanel.SetActive(false);
            settings.gameObject.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(settings.FirstSelection);
        }

        private void Close()
        {
            settings.gameObject.SetActive(false);
            menuPanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(settingsButton.gameObject);
        }
    }
}
