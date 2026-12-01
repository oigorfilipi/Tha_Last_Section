using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class AchievementsMenu : MonoBehaviour
    {
        [SerializeField] private AchievementDefinition achievement;
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private GameObject panel;
        [SerializeField] private Button achievementsButton;
        [SerializeField] private Button backButton;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text description;
        [SerializeField] private TMP_Text progress;
        [SerializeField] private Image icon;

        private void Update()
        {
            if (!panel.activeSelf)
                return;

            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
                Close();
            else if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null)
                EventSystem.current.SetSelectedGameObject(backButton.gameObject);
        }

        public void Open()
        {
            if (!menuPanel.activeSelf)
                return;

            var unlocked = achievement.IsUnlocked;
            var hidden = achievement.HiddenUntilUnlocked && !unlocked;
            title.text = hidden ? "Conquista oculta" : achievement.Title;
            description.text = hidden ? "Uma descoberta opcional no Cine Aurora." : achievement.Description;
            progress.text = unlocked ? "1/1 · Desbloqueada" : "0/1 · Bloqueada";
            icon.sprite = hidden ? null : achievement.Icon;
            icon.enabled = icon.sprite != null;

            menuPanel.SetActive(false);
            panel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(backButton.gameObject);
        }

        public void Close()
        {
            if (!panel.activeSelf)
                return;

            panel.SetActive(false);
            menuPanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(achievementsButton.gameObject);
        }
    }
}
