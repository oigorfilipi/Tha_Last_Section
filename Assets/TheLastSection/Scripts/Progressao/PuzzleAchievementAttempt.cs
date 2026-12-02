using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheLastSection
{
    internal static class PuzzleAchievementAttempt
    {
        private static Scene scene;
        private static bool usedHint;
        private static bool changedEra;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => scene = default;

        internal static void OpenedHint()
        {
            CheckScene();
            usedHint = true;
        }

        internal static void ChangedEra()
        {
            CheckScene();
            changedEra = true;
        }

        internal static void Completed()
        {
            CheckScene();
            if (!usedHint)
                AchievementCatalog.RecordEvent(AchievementRule.UnaidedPuzzle);
            if (changedEra)
                AchievementCatalog.RecordEvent(AchievementRule.TemporalPuzzle);
        }

        private static void CheckScene()
        {
            var active = SceneManager.GetActiveScene();
            if (active == scene)
                return;

            scene = active;
            usedHint = false;
            changedEra = false;
        }
    }
}
