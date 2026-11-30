using TMPro;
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
        [SerializeField] private TMP_Text warning;
        [SerializeField] private TMP_Text confirmLabel;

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

            var saved = CampaignProgress.HasSavedProgress;
            warning.text = saved
                ? "As memórias, fases liberadas e os itens desta campanha serão apagados."
                : "Lia começa a investigar o Cine Aurora pela Cabine.";
            confirmLabel.text = saved ? "Reiniciar campanha" : "Começar jogo";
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
            if (confirmationPanel.activeSelf && sceneFlow.StartNewCampaign())
                confirmationPanel.SetActive(false);
        }
    }
}
