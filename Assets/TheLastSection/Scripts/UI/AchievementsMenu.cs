using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class AchievementsMenu : MonoBehaviour
    {
        [SerializeField] private AchievementCatalog catalog;
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private GameObject panel;
        [SerializeField] private Button achievementsButton;
        [SerializeField] private Button backButton;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text description;
        [SerializeField] private TMP_Text progress;
        [SerializeField] private TMP_Text total;
        [SerializeField] private TMP_Text page;
        [SerializeField] private Image icon;

        private int current;

        private void Update()
        {
            if (!panel.activeSelf)
                return;

            var keyboard = Keyboard.current;
            if (keyboard?.escapeKey.wasPressedThisFrame == true)
                Close();
            else if (keyboard?.pageUpKey.wasPressedThisFrame == true)
                Previous();
            else if (keyboard?.pageDownKey.wasPressedThisFrame == true)
                Next();
            else if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null)
                EventSystem.current.SetSelectedGameObject(backButton.gameObject);
        }

        public void Open()
        {
            if (!menuPanel.activeSelf)
                return;

            current = 0;
            menuPanel.SetActive(false);
            panel.SetActive(true);
            Refresh();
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

        public void Previous() => Move(-1);

        public void Next() => Move(1);

        private void Move(int direction)
        {
            var index = current + direction;
            if (!panel.activeSelf || index < 0 || index >= catalog.Entries.Length)
                return;

            current = index;
            Refresh();
            if (EventSystem.current != null &&
                (EventSystem.current.currentSelectedGameObject == previousButton.gameObject && !previousButton.interactable ||
                 EventSystem.current.currentSelectedGameObject == nextButton.gameObject && !nextButton.interactable))
                EventSystem.current.SetSelectedGameObject(backButton.gameObject);
        }

        private void Refresh()
        {
            var entries = catalog.Entries;
            var unlockedCount = 0;
            foreach (var definition in entries)
                if (definition.IsUnlocked)
                    unlockedCount++;

            total.text = $"{unlockedCount}/{entries.Length} desbloqueadas";
            previousButton.interactable = current > 0;
            nextButton.interactable = current + 1 < entries.Length;
            page.text = entries.Length > 0 ? $"{current + 1}/{entries.Length}" : "0/0";
            var backNavigation = backButton.navigation;
            backNavigation.selectOnLeft = nextButton.interactable ? nextButton : previousButton;
            backButton.navigation = backNavigation;
            var previousNavigation = previousButton.navigation;
            previousNavigation.selectOnRight = nextButton.interactable ? nextButton : backButton;
            previousButton.navigation = previousNavigation;

            var achievement = entries.Length > 0 ? entries[current] : null;
            if (achievement == null)
            {
                title.text = "Sem conquistas";
                description.text = "";
                progress.text = "";
                icon.enabled = false;
                return;
            }

            var unlocked = achievement.IsUnlocked;
            var hidden = achievement.HiddenUntilUnlocked && !unlocked;
            title.text = hidden ? "Conquista oculta" : achievement.Title;
            description.text = hidden ? "Uma descoberta opcional no Cine Aurora." : achievement.Description;
            var state = unlocked ? "Desbloqueada" : achievement.Progress > 0 ? "Em andamento" : "Bloqueada";
            progress.text = $"{achievement.Progress}/{achievement.Target} · {state}";
            icon.sprite = hidden ? null : achievement.Icon;
            icon.enabled = icon.sprite != null;
            icon.color = unlocked ? Color.white : new Color(.55f, .63f, .72f, .82f);
        }
    }
}
