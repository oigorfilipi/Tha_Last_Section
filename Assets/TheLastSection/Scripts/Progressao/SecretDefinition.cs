using UnityEngine;

namespace TheLastSection
{
    public enum SecretCategory { Relic, Document, Film }

    [CreateAssetMenu(menuName = "The Last Section/Item da coleção")]
    public sealed class SecretDefinition : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private SecretCategory category;
        [SerializeField] private string title;
        [SerializeField, TextArea] private string description;
        [SerializeField] private Sprite icon;
        [SerializeField] private AchievementDefinition legacyDiscovery;

        private string SaveKey => "TheLastSection.Secrets." + id;

        internal SecretCategory Category => category;
        internal string Title => title;
        internal string Description => description;
        internal Sprite Icon => icon;
        public bool IsDiscovered => legacyDiscovery != null ? legacyDiscovery.IsUnlocked :
            !string.IsNullOrWhiteSpace(id) && PlayerPrefs.GetInt(SaveKey) != 0;

        internal bool Discover()
        {
            if (legacyDiscovery != null || string.IsNullOrWhiteSpace(id) || IsDiscovered)
                return false;

            PlayerPrefs.SetInt(SaveKey, 1);
            AchievementCatalog.SyncDiscoveries(discovered: true);
            return true;
        }
    }
}
