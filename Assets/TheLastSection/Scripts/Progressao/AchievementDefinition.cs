using UnityEngine;

namespace TheLastSection
{
    internal enum AchievementRule
    {
        Discovery,
        Cabin,
        Memories,
        Finale,
        Relics,
        SecretDocuments,
        FilmReferences,
        NewCampaign,
        LitCorridor,
        HiddenCache,
        FirstSeat,
        UnaidedPuzzle,
        TemporalPuzzle
    }

    [CreateAssetMenu(menuName = "The Last Section/Conquista")]
    public sealed class AchievementDefinition : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string title;
        [SerializeField, TextArea] private string description;
        [SerializeField] private Sprite icon;
        [SerializeField] private bool hiddenUntilUnlocked;
        [SerializeField] private AchievementRule rule;
        [SerializeField, Min(1)] private int target = 1;

        internal string Title => title;
        internal string Description => description;
        internal Sprite Icon => icon;
        internal bool HiddenUntilUnlocked => hiddenUntilUnlocked;
        internal AchievementRule Rule => rule;
        internal int Target => rule is AchievementRule.Memories or AchievementRule.Relics or
            AchievementRule.SecretDocuments or AchievementRule.FilmReferences ? Mathf.Max(1, target) : 1;
        internal int Progress => string.IsNullOrWhiteSpace(id) ? 0 : Mathf.Clamp(PlayerPrefs.GetInt(SaveKey), 0, Target);

        private string SaveKey => "TheLastSection.Achievements." + id;

        public bool IsUnlocked => Progress == Target;

        internal bool RecordProgress(int progress)
        {
            progress = Mathf.Clamp(progress, 0, Target);
            if (string.IsNullOrWhiteSpace(id) || progress <= Progress)
                return false;

            PlayerPrefs.SetInt(SaveKey, progress);
            return true;
        }

        internal bool TryUnlock()
        {
            if (!RecordProgress(Target))
                return false;

            PlayerPrefs.Save();
            return true;
        }
    }
}
