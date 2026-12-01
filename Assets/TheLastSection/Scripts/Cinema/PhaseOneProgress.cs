using UnityEngine;

namespace TheLastSection
{
    public static class PhaseOneProgress
    {
        internal const string SaveKey = "TheLastSection.Cabine.Progress";
        private const int Memory = 1;
        private const int Incident = 2;

        public static bool HasMemory => (PlayerPrefs.GetInt(SaveKey) & Memory) != 0;
        public static bool HasIncident => (PlayerPrefs.GetInt(SaveKey) & Incident) != 0;

        public static void RecordVictory(bool hasIncident)
        {
            var previous = PlayerPrefs.GetInt(SaveKey);
            var updated = previous | Memory;
            if (hasIncident)
                updated |= Incident;

            if (updated == previous)
                return;

            PlayerPrefs.SetInt(SaveKey, updated);
            AchievementCatalog.SyncCampaign(completedPhase: true);
        }
    }
}
