using UnityEngine;

namespace TheLastSection
{
    public static class TicketOfficeProgress
    {
        internal const string SaveKey = "TheLastSection.Bilheteria.Record";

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
