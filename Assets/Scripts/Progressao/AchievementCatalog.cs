using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheLastSection
{
    public sealed class AchievementCatalog : ScriptableObject
    {
        [SerializeField] private AchievementDefinition[] entries = Array.Empty<AchievementDefinition>();

        private static AchievementCatalog current;
        private static AchievementCatalog Current => current != null ? current :
            current = Resources.Load<AchievementCatalog>("Conquistas");
        internal AchievementDefinition[] Entries => entries;
        internal static event Action<AchievementDefinition> Unlocked;

        internal static void SyncCampaign(bool completedPhase = false)
        {
            var memories = CampaignProgress.CompletedCount;
            UpdateProgress(achievement => achievement.Rule switch
            {
                AchievementRule.Cabin => PhaseOneProgress.HasMemory ? 1 : 0,
                AchievementRule.Memories => memories,
                AchievementRule.Finale => FinaleProgress.HasRecord ? 1 : 0,
                _ => 0
            }, completedPhase, completedPhase);

            if (!completedPhase)
                SyncDiscoveries();
        }

        internal static void SyncDiscoveries(bool discovered = false)
        {
            var archive = SecretArchive.Current;
            var relics = archive?.Found(SecretCategory.Relic) ?? 0;
            var documents = archive?.Found(SecretCategory.Document) ?? 0;
            var films = archive?.Found(SecretCategory.Film) ?? 0;
            UpdateProgress(achievement => achievement.Rule switch
            {
                AchievementRule.Relics => relics,
                AchievementRule.SecretDocuments => documents,
                AchievementRule.FilmReferences => films,
                _ => 0
            }, discovered, discovered);
        }

        internal static void RecordEvent(AchievementRule rule) =>
            UpdateProgress(achievement => achievement.Rule == rule ? 1 : 0, false, true);

        private static void UpdateProgress(Func<AchievementDefinition, int> evaluate, bool changed, bool notify)
        {
            List<AchievementDefinition> unlocked = null;
            var catalog = Current;
            if (catalog != null)
                foreach (var achievement in catalog.entries)
                {
                    if (achievement == null || !achievement.RecordProgress(evaluate(achievement)))
                        continue;

                    changed = true;
                    if (notify && achievement.IsUnlocked)
                        (unlocked ??= new List<AchievementDefinition>()).Add(achievement);
                }

            if (changed)
                PlayerPrefs.Save();

            if (unlocked != null)
                foreach (var achievement in unlocked)
                    Unlocked?.Invoke(achievement);
        }
    }
}
