using UnityEngine;

namespace TheLastSection
{
    public static class MaintenanceProgress
    {
        internal const string SaveKey = "TheLastSection.Manutencao.Record";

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
