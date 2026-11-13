using UnityEngine;
using UnityEngine.Audio;

namespace TheLastSection
{
    public sealed class AudioVolumeSettings : MonoBehaviour
    {
        private const string MasterKey = "TheLastSection.Audio.Master";
        private const string MusicKey = "TheLastSection.Audio.Music";
        private const string EffectsKey = "TheLastSection.Audio.Effects";

        [SerializeField] private AudioMixer mixer;

        public static (float master, float music, float effects) Load()
        {
            return (ReadVolume(MasterKey), ReadVolume(MusicKey), ReadVolume(EffectsKey));
        }

        private void Start()
        {
            var (master, music, effects) = Load();
            Apply(master, music, effects);
        }

        public void ApplyAndStore(float master, float music, float effects)
        {
            Apply(master, music, effects);
            PlayerPrefs.SetFloat(MasterKey, master);
            PlayerPrefs.SetFloat(MusicKey, music);
            PlayerPrefs.SetFloat(EffectsKey, effects);
        }

        private void Apply(float master, float music, float effects)
        {
            mixer.SetFloat("MasterVolume", ToDecibels(master));
            mixer.SetFloat("MusicVolume", ToDecibels(music));
            mixer.SetFloat("EffectsVolume", ToDecibels(effects));
        }

        private static float ReadVolume(string key)
        {
            float value = PlayerPrefs.GetFloat(key, 1f);
            return float.IsNaN(value) ? 1f : Mathf.Clamp01(value);
        }

        private static float ToDecibels(float value)
        {
            return 20f * Mathf.Log10(Mathf.Max(value, 0.0001f));
        }
    }
}
