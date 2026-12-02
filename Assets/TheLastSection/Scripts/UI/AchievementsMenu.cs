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
        [SerializeField] private Button collectionButton;
        [SerializeField] private TMP_Text collectionLabel;
        [SerializeField] private TMP_Text sectionHeading;

        private int current;
        private bool browsingCollection;

        private int PageCount => browsingCollection ? SecretArchive.Current.Items.Length : catalog.Entries.Length;

        private void Awake()
        {
            if (collectionButton == null)
                return;

            var back = backButton.navigation;
            back.selectOnUp = collectionButton;
            backButton.navigation = back;
            var collection = collectionButton.navigation;
            collection.selectOnDown = backButton;
            collectionButton.navigation = collection;
        }

        private void Update()
        {
            if (!panel.activeSelf)
                return;

            var keyboard = Keyboard.current;
            if (keyboard?.escapeKey.wasPressedThisFrame == true)
                Close();
            else if (keyboard?.tabKey.wasPressedThisFrame == true)
                ToggleCollection();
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
            browsingCollection = false;
            AchievementCatalog.SyncDiscoveries();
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

        public void ToggleCollection()
        {
            if (!panel.activeSelf || collectionButton == null || SecretArchive.Current == null)
                return;

            browsingCollection = !browsingCollection;
            current = 0;
            Refresh();
            EventSystem.current?.SetSelectedGameObject(collectionButton.gameObject);
        }

        public void Previous() => Move(-1);

        public void Next() => Move(1);

        private void Move(int direction)
        {
            var index = current + direction;
            if (!panel.activeSelf || index < 0 || index >= PageCount)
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
            var count = PageCount;
            if (collectionLabel != null)
                collectionLabel.text = browsingCollection ? "Conquistas  [Tab]" : "Coleção  [Tab]";
            if (sectionHeading != null)
                sectionHeading.text = browsingCollection ? "Coleção" : "Conquistas";

            previousButton.interactable = current > 0;
            nextButton.interactable = current + 1 < count;
            page.text = count > 0 ? $"{current + 1}/{count}" : "0/0";
            var backNavigation = backButton.navigation;
            backNavigation.selectOnLeft = nextButton.interactable ? nextButton : previousButton;
            backButton.navigation = backNavigation;
            var previousNavigation = previousButton.navigation;
            previousNavigation.selectOnRight = nextButton.interactable ? nextButton : backButton;
            previousButton.navigation = previousNavigation;

            if (browsingCollection)
                ShowCollection();
            else
                ShowAchievements();
        }

        private void ShowAchievements()
        {
            var entries = catalog.Entries;
            var unlockedCount = 0;
            foreach (var definition in entries)
                if (definition != null && definition.IsUnlocked)
                    unlockedCount++;

            total.text = $"{unlockedCount}/{entries.Length} desbloqueadas";
            var achievement = entries.Length > 0 ? entries[current] : null;
            if (achievement == null)
            {
                SetCard("Sem conquistas", "", "", null, false);
                return;
            }

            var unlocked = achievement.IsUnlocked;
            var hidden = achievement.HiddenUntilUnlocked && !unlocked;
            var state = unlocked ? "Desbloqueada" : achievement.Progress > 0 ? "Em andamento" : "Bloqueada";
            SetCard(hidden ? "Conquista oculta" : achievement.Title,
                hidden ? "Uma descoberta opcional no Cine Aurora." : achievement.Description,
                hidden ? $"0/1 · {state}" : $"{achievement.Progress}/{achievement.Target} · {state}",
                hidden ? null : achievement.Icon, unlocked);
        }

        private void ShowCollection()
        {
            var items = SecretArchive.Current.Items;
            var found = 0;
            foreach (var item in items)
                if (item != null && item.IsDiscovered)
                    found++;

            total.text = $"{found}/{items.Length} descobertas";
            var definition = items.Length > 0 ? items[current] : null;
            if (definition == null)
            {
                SetCard("Coleção", "", "", null, false);
                return;
            }

            var category = definition.Category switch
            {
                SecretCategory.Relic => "Relíquia",
                SecretCategory.Document => "Documento",
                _ => "Referência cinematográfica"
            };
            var discovered = definition.IsDiscovered;
            SetCard(discovered ? definition.Title : category + " por descobrir",
                discovered ? definition.Description : "Explore o cinema nas duas épocas.",
                category + (discovered ? " · Na coleção" : " · A descobrir"),
                discovered ? definition.Icon : null, discovered);
        }

        private void SetCard(string name, string copy, string state, Sprite art, bool unlocked)
        {
            title.text = name;
            description.text = copy;
            progress.text = state;
            icon.sprite = art;
            icon.enabled = art != null;
            icon.color = unlocked ? Color.white : new Color(.55f, .63f, .72f, .82f);
        }
    }
}
