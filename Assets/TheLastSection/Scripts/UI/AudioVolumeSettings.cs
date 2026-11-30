using UnityEngine;
using UnityEngine.Audio;

namespace TheLastSection
{
    public sealed class AudioVolumeSettings : MonoBehaviour
    {
        private const string MasterKey = "TheLastSection.Audio.Master";
        private const string MusicKey = "TheLastSection.Audio.Music";
        private const string EffectsKey = "TheLastSection.Audio.Effects";
        private const string AmbienceKey = "TheLastSection.Audio.Ambience";

        [SerializeField] private AudioMixer mixer;

        public static (float master, float music, float effects, float ambience) Load()
        {
            float effects = ReadVolume(EffectsKey);
            return (ReadVolume(MasterKey), ReadVolume(MusicKey), effects, ReadVolume(AmbienceKey, effects));
        }

        private void Start()
        {
            var (master, music, effects, ambience) = Load();
            Apply(master, music, effects, ambience);
        }

        public void ApplyAndStore(float master, float music, float effects, float ambience)
        {
            Apply(master, music, effects, ambience);
            PlayerPrefs.SetFloat(MasterKey, master);
            PlayerPrefs.SetFloat(MusicKey, music);
            PlayerPrefs.SetFloat(EffectsKey, effects);
            PlayerPrefs.SetFloat(AmbienceKey, ambience);
        }

        private void Apply(float master, float music, float effects, float ambience)
        {
            mixer.SetFloat("MasterVolume", ToDecibels(master));
            mixer.SetFloat("MusicVolume", ToDecibels(music));
            mixer.SetFloat("EffectsVolume", ToDecibels(effects));
            mixer.SetFloat("AmbienceVolume", ToDecibels(ambience));
        }

        private static float ReadVolume(string key, float fallback = 1f)
        {
            float value = PlayerPrefs.GetFloat(key, fallback);
            return float.IsNaN(value) ? fallback : Mathf.Clamp01(value);
        }

        private static float ToDecibels(float value)
        {
            return 20f * Mathf.Log10(Mathf.Max(value, 0.0001f));
        }
    }
}
