using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class DisplaySettingsMenu : MonoBehaviour
    {
        [SerializeField] private Button resolutionButton;
        [SerializeField] private TMP_Text resolutionValue;
        [SerializeField] private TMP_Text modeValue;
        [SerializeField] private TMP_Text qualityValue;
        [SerializeField] private TMP_Text postProcessingValue;
        [SerializeField] private AudioVolumeSettings audioSettings;
        [SerializeField] private Slider masterVolume;
        [SerializeField] private Slider musicVolume;
        [SerializeField] private Slider effectsVolume;
        [SerializeField] private Slider ambienceVolume;
        [SerializeField] private TMP_Text masterValue;
        [SerializeField] private TMP_Text musicValue;
        [SerializeField] private TMP_Text effectsValue;
        [SerializeField] private TMP_Text ambienceValue;
        [SerializeField] private TMP_Text status;

        private int resolution;
        private FullScreenMode mode;
        private bool reducedQuality;
        private bool postProcessing;

        public event Action BackRequested;

        public GameObject FirstSelection => resolutionButton.gameObject;

        private void OnEnable()
        {
            (resolution, mode) = DisplaySettings.Load();
            var availableMode = DisplaySettings.AvailableMode(resolution, mode);
            status.text = availableMode == mode ? "" : "A janela salva excede a área disponível neste monitor.";
            mode = availableMode;
            reducedQuality = GameGraphicsSettings.UsesReducedQuality;
            postProcessing = GameGraphicsSettings.PostProcessingEnabled;

            var (master, music, effects, ambience) = AudioVolumeSettings.Load();
            masterVolume.SetValueWithoutNotify(master);
            musicVolume.SetValueWithoutNotify(music);
            effectsVolume.SetValueWithoutNotify(effects);
            ambienceVolume.SetValueWithoutNotify(ambience);
            RefreshVolumeLabels();
            RefreshLabels();
        }

        public void Back() => BackRequested?.Invoke();

        public void NextResolution()
        {
            resolution = DisplaySettings.NextResolution(resolution);
            ShowPending();
        }

        public void ToggleMode()
        {
            mode = mode == FullScreenMode.Windowed ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            ShowPending();
        }

        public void ToggleQuality()
        {
            reducedQuality = !reducedQuality;
            ShowPending();
        }

        public void TogglePostProcessing()
        {
            postProcessing = !postProcessing;
            ShowPending();
        }

        public void OnVolumeChanged()
        {
            RefreshVolumeLabels();
            status.text = "Alterações pendentes. Selecione Aplicar.";
        }

        public void Apply()
        {
            if (!DisplaySettings.TryApplyAndStore(resolution, mode))
            {
                status.text = "Esta resolução não cabe em janela. Escolha tela cheia ou reduza a resolução.";
                return;
            }

            GameGraphicsSettings.ApplyAndStore(reducedQuality, postProcessing);
            audioSettings.ApplyAndStore(masterVolume.value, musicVolume.value, effectsVolume.value, ambienceVolume.value);
            PlayerPrefs.Save();

#if UNITY_EDITOR
            status.text = "Preferências salvas. Teste o modo de exibição no executável do Windows.";
#else
            status.text = "Configurações aplicadas.";
#endif
        }

        private void ShowPending()
        {
            RefreshLabels();
            status.text = "Alterações pendentes. Selecione Aplicar.";
        }

        private void RefreshVolumeLabels()
        {
            masterValue.text = FormatVolume(masterVolume.value);
            musicValue.text = FormatVolume(musicVolume.value);
            effectsValue.text = FormatVolume(effectsVolume.value);
            ambienceValue.text = FormatVolume(ambienceVolume.value);
        }

        private static string FormatVolume(float value) => $"{Mathf.RoundToInt(value * 100f)}%";

        private void RefreshLabels()
        {
            var size = DisplaySettings.ResolutionAt(resolution);
            resolutionValue.text = $"{size.x} × {size.y}";
            modeValue.text = mode == FullScreenMode.Windowed ? "Janela" : "Tela cheia sem bordas";
            qualityValue.text = reducedQuality ? "Econômica" : "Padrão";
            postProcessingValue.text = postProcessing ? "Ligado" : "Desligado";
        }
    }
}
