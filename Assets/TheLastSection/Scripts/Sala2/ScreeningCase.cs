using UnityEngine;

namespace TheLastSection
{
    public enum FilmLens { Lens35 = 35, Lens50 = 50, Lens85 = 85 }
    public enum FilmFrame { Frame12 = 12, Frame17 = 17, Frame23 = 23 }

    [CreateAssetMenu(menuName = "The Last Section/Caso da Sala 2", fileName = "CasoSala2")]
    public sealed class ScreeningCase : ScriptableObject
    {
        [SerializeField] private string openingTitle;
        [SerializeField, TextArea(3, 8)] private string openingBody;
        [SerializeField] private string cueTitle;
        [SerializeField, TextArea(3, 8)] private string cueBody;
        [SerializeField] private string recordTitle;
        [SerializeField, TextArea(3, 8)] private string recordBody;
        [SerializeField] private FilmLens requiredLens = FilmLens.Lens50;
        [SerializeField] private FilmFrame requiredFrame = FilmFrame.Frame17;
        [SerializeField] private Texture2D alternateImage;
        [SerializeField] private Texture2D blurredImage;
        [SerializeField] private Texture2D deliveryImage;

        public string OpeningTitle => openingTitle;
        public string OpeningBody => openingBody;
        public string CueTitle => cueTitle;
        public string CueBody => cueBody;
        public string RecordTitle => recordTitle;
        public string RecordBody => recordBody;
        public FilmLens RequiredLens => requiredLens;
        public FilmFrame RequiredFrame => requiredFrame;
        public Texture2D AlternateImage => alternateImage;
        public Texture2D BlurredImage => blurredImage;
        public Texture2D DeliveryImage => deliveryImage;
    }
}
