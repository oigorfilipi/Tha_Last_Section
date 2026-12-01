using UnityEngine;

namespace TheLastSection
{
    [CreateAssetMenu(menuName = "The Last Section/Conquista")]
    public sealed class AchievementDefinition : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string title;
        [SerializeField, TextArea] private string description;
        [SerializeField] private Sprite icon;
        [SerializeField] private bool hiddenUntilUnlocked;

        internal string Title => title;
        internal string Description => description;
        internal Sprite Icon => icon;
        internal bool HiddenUntilUnlocked => hiddenUntilUnlocked;

        private string SaveKey => "TheLastSection.Achievements." + id;

        public bool IsUnlocked => !string.IsNullOrWhiteSpace(id) && PlayerPrefs.GetInt(SaveKey, 0) == 1;

        internal bool TryUnlock()
        {
            if (string.IsNullOrWhiteSpace(id) || IsUnlocked)
                return false;

            PlayerPrefs.SetInt(SaveKey, 1);
            PlayerPrefs.Save();
            return true;
        }
    }
}
