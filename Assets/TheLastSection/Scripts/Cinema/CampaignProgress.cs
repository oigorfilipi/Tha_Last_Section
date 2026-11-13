using UnityEngine;

namespace TheLastSection
{
    internal static class CampaignProgress
    {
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
            PlayerPrefs.Save();
        }
    }
}
