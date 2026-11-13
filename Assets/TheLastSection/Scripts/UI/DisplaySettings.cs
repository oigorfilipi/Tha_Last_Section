using UnityEngine;

namespace TheLastSection
{
    internal static class DisplaySettings
    {
        private const string ResolutionKey = "TheLastSection.Display.Resolution";
        private const string ModeKey = "TheLastSection.Display.Mode";
        private const int DefaultResolution = 1;
        private const FullScreenMode DefaultMode = FullScreenMode.FullScreenWindow;

        private static readonly Vector2Int[] Resolutions =
        {
            new Vector2Int(1280, 720),
            new Vector2Int(1920, 1080),
            new Vector2Int(3840, 2160)
        };

        public static Vector2Int ResolutionAt(int index) => Resolutions[index];

        public static int NextResolution(int index) => (index + 1) % Resolutions.Length;

        public static (int resolution, FullScreenMode mode) Load()
        {
            int resolution = PlayerPrefs.GetInt(ResolutionKey, DefaultResolution);
            if (resolution < 0 || resolution >= Resolutions.Length)
                resolution = DefaultResolution;

            int mode = PlayerPrefs.GetInt(ModeKey, (int)DefaultMode);
            return (resolution, mode == (int)FullScreenMode.Windowed ? FullScreenMode.Windowed : DefaultMode);
        }

        public static FullScreenMode AvailableMode(int resolution, FullScreenMode mode)
        {
#if !UNITY_EDITOR
            if (mode == FullScreenMode.Windowed)
            {
                var area = Screen.mainWindowDisplayInfo.workArea;
                var size = ResolutionAt(resolution);
                if (area.width > 0 && area.height > 0 && (size.x >= area.width || size.y >= area.height))
                    return FullScreenMode.FullScreenWindow;
            }
#endif
            return mode;
        }

        public static bool TryApplyAndSave(int resolution, FullScreenMode mode)
        {
            if (AvailableMode(resolution, mode) != mode)
                return false;

            Apply(resolution, mode);
            PlayerPrefs.SetInt(ResolutionKey, resolution);
            PlayerPrefs.SetInt(ModeKey, (int)mode);
            PlayerPrefs.Save();
            return true;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ApplyAtStartup()
        {
            var (resolution, mode) = Load();
            Apply(resolution, AvailableMode(resolution, mode));
        }

        private static void Apply(int resolution, FullScreenMode mode)
        {
#if !UNITY_EDITOR
            var size = ResolutionAt(resolution);
            Screen.SetResolution(size.x, size.y, mode);
#endif
        }
    }
}
