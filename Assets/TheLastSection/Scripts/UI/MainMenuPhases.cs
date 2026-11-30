using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class MainMenuPhases : MonoBehaviour
    {
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private GameObject phasesPanel;
        [SerializeField] private Button phasesButton;
        [SerializeField] private Button firstPhaseButton;

        private void Update()
        {
            if (!phasesPanel.activeSelf)
                return;

            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
                Close();
            else if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null)
                EventSystem.current.SetSelectedGameObject(firstPhaseButton.gameObject);
        }

        public void Open()
        {
            if (!mainPanel.activeSelf)
                return;

            mainPanel.SetActive(false);
            phasesPanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(firstPhaseButton.gameObject);
        }

        public void Close()
        {
            if (!phasesPanel.activeSelf)
                return;

            phasesPanel.SetActive(false);
            mainPanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(phasesButton.gameObject);
        }
    }
}
