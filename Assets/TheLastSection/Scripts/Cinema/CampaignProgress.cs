using System;
using UnityEngine;

namespace TheLastSection
{
    internal static class CampaignProgress
    {
        private static readonly Func<bool>[] Completions =
        {
            () => PhaseOneProgress.HasMemory,
            () => TicketOfficeProgress.HasRecord,
            () => MaintenanceProgress.HasRecord,
            () => DepotProgress.HasRecord,
            () => CorridorProgress.HasRecord,
            () => ScreeningProgress.HasRecord,
            () => LobbyProgress.HasRecord,
            () => AdministrationProgress.HasRecord,
            () => ArchiveProgress.HasRecord,
            () => FinaleProgress.HasRecord
        };

        public static bool HasSavedProgress => Array.Exists(Completions, completed => completed()) ||
            PlayerPrefs.HasKey(PlayerInventory.SaveKey);

        public static int CompletedCount
        {
            get
            {
                var count = 0;
                foreach (var completed in Completions)
                    if (completed()) count++;
                return count;
            }
        }

        public static int FirstIncompletePhase
        {
            get
            {
                for (var index = 0; index < Completions.Length; index++)
                    if (!Completions[index]())
                        return index;

                return Completions.Length;
            }
        }

        public static bool IsPhaseUnlocked(int index) =>
            index >= 0 && index < Completions.Length && index <= FirstIncompletePhase;

        public static void Reset()
        {
            PlayerPrefs.DeleteKey(PhaseOneProgress.SaveKey);
            PlayerPrefs.DeleteKey(TicketOfficeProgress.SaveKey);
            PlayerPrefs.DeleteKey(MaintenanceProgress.SaveKey);
            PlayerPrefs.DeleteKey(DepotProgress.SaveKey);
            PlayerPrefs.DeleteKey(CorridorProgress.SaveKey);
            PlayerPrefs.DeleteKey(ScreeningProgress.SaveKey);
            PlayerPrefs.DeleteKey(LobbyProgress.SaveKey);
            PlayerPrefs.DeleteKey(AdministrationProgress.SaveKey);
            PlayerPrefs.DeleteKey(ArchiveProgress.SaveKey);
            PlayerPrefs.DeleteKey(FinaleProgress.SaveKey);
            PlayerPrefs.DeleteKey(PlayerInventory.SaveKey);
            PlayerPrefs.Save();
        }
    }
}
