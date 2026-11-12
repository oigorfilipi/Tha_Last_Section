using UnityEngine;

namespace TheLastSection
{
    public static class ScreeningProgress
    {
        private const string SaveKey = "TheLastSection.Sala2.Record";

        public static bool HasRecord => PlayerPrefs.GetInt(SaveKey) != 0;

        public static void RecordDiscovery()
        {
            if (HasRecord)
                return;

            PlayerPrefs.SetInt(SaveKey, 1);
            PlayerPrefs.Save();
        }
    }
}
