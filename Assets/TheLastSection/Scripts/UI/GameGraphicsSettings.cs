using System;
using UnityEngine;

namespace TheLastSection
{
    internal static class GameGraphicsSettings
    {
        private const string QualityKey = "TheLastSection.Graphics.ReducedQuality";
        private const string PostProcessingKey = "TheLastSection.Graphics.PostProcessing";
        private const string StandardQuality = "PC";
        private const string ReducedQuality = "Mobile";

        public static event Action<bool> PostProcessingChanged;

        public static bool UsesReducedQuality => PlayerPrefs.GetInt(QualityKey, 0) == 1;
        public static bool PostProcessingEnabled => PlayerPrefs.GetInt(PostProcessingKey, 1) != 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ApplyAtStartup()
        {
            ApplyQuality(UsesReducedQuality);
        }

        public static void ApplyAndStore(bool reducedQuality, bool postProcessing)
        {
            var previousPostProcessing = PostProcessingEnabled;
            ApplyQuality(reducedQuality);
            PlayerPrefs.SetInt(QualityKey, reducedQuality ? 1 : 0);
            PlayerPrefs.SetInt(PostProcessingKey, postProcessing ? 1 : 0);
            if (postProcessing != previousPostProcessing)
                PostProcessingChanged?.Invoke(postProcessing);
        }

        private static void ApplyQuality(bool reducedQuality)
        {
            var names = QualitySettings.names;
            int index = Array.IndexOf(names, reducedQuality ? ReducedQuality : StandardQuality);
            if (index >= 0 && index != QualitySettings.GetQualityLevel())
                QualitySettings.SetQualityLevel(index, true);
        }
    }
}
