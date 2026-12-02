using UnityEngine;

namespace TheLastSection
{
    public static class CorridorProgress
    {
        internal const string SaveKey = "TheLastSection.Corredor.Record";

        public static bool HasRecord => PlayerPrefs.GetInt(SaveKey) != 0;

        public static void RecordDiscovery()
        {
            if (HasRecord)
                return;

            PlayerPrefs.SetInt(SaveKey, 1);
            AchievementCatalog.SyncCampaign(completedPhase: true);
        }
    }
}
