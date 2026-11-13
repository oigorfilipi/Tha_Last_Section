using UnityEngine;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class DisplaySettingsMenu : MonoBehaviour
    {
        [SerializeField] private Button resolutionButton;
        [SerializeField] private Text resolutionValue;
        [SerializeField] private Text modeValue;
        [SerializeField] private Text status;

        private int resolution;
        private FullScreenMode mode;

        public GameObject FirstSelection => resolutionButton.gameObject;

        private void OnEnable()
        {
            (resolution, mode) = DisplaySettings.Load();
            var availableMode = DisplaySettings.AvailableMode(resolution, mode);
            status.text = availableMode == mode ? "" : "A janela salva excede a área disponível neste monitor.";
            mode = availableMode;
            RefreshLabels();
        }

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

        public void Apply()
        {
            if (!DisplaySettings.TryApplyAndSave(resolution, mode))
            {
                status.text = "Esta resolução não cabe em janela. Escolha tela cheia ou reduza a resolução.";
                return;
            }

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

        private void RefreshLabels()
        {
            var size = DisplaySettings.ResolutionAt(resolution);
            resolutionValue.text = $"{size.x} × {size.y}";
            modeValue.text = mode == FullScreenMode.Windowed ? "Janela" : "Tela cheia sem bordas";
        }
    }
}
