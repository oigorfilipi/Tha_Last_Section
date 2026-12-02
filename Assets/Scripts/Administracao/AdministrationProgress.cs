using UnityEngine;

namespace TheLastSection
{
    public static class AdministrationProgress
    {
        internal const string SaveKey = "TheLastSection.Administracao.Record";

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
