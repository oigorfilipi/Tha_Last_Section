using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheLastSection
{
    public sealed class AchievementCatalog : ScriptableObject
    {
        [SerializeField] private AchievementDefinition[] entries = Array.Empty<AchievementDefinition>();

        private static AchievementCatalog current;

        internal AchievementDefinition[] Entries => entries;
        internal static event Action<AchievementDefinition> Unlocked;

        internal static void SyncCampaign(bool completedPhase = false)
        {
            if (current == null)
                current = Resources.Load<AchievementCatalog>("Conquistas");

            List<AchievementDefinition> unlocked = null;
            var changed = completedPhase;
            if (current != null)
            {
                var memories = CampaignProgress.CompletedCount;
                foreach (var achievement in current.entries)
                {
                    var progress = achievement.Rule switch
                    {
                        AchievementRule.Cabin => PhaseOneProgress.HasMemory ? 1 : 0,
                        AchievementRule.Memories => memories,
                        AchievementRule.Finale => FinaleProgress.HasRecord ? 1 : 0,
                        _ => 0
                    };

                    if (!achievement.RecordProgress(progress))
                        continue;

                    changed = true;
                    if (completedPhase && achievement.IsUnlocked)
                        (unlocked ??= new List<AchievementDefinition>()).Add(achievement);
                }
            }

            if (changed)
                PlayerPrefs.Save();

            if (unlocked != null)
                foreach (var achievement in unlocked)
                    Unlocked?.Invoke(achievement);
        }
    }
}
