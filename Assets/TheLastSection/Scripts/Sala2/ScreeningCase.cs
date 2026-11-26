using System;
using UnityEngine;

namespace TheLastSection
{
    public enum FilmLens { Lens35 = 35, Lens50 = 50, Lens85 = 85 }
    public enum FilmFrame { Frame12 = 12, Frame17 = 17, Frame23 = 23 }

    internal enum ScreeningGoal { FindCue, PrepareProjection, ReviewFrame, ReviewFocus, WaitForImage, ReadRecord }

    [CreateAssetMenu(menuName = "The Last Section/Caso da Sala 2", fileName = "CasoSala2")]
    public sealed class ScreeningCase : ScriptableObject
    {
        [Serializable]
        internal sealed class Step
        {
            [SerializeField] private ScreeningGoal goal;
            [SerializeField] private string objective;
            [SerializeField, TextArea(2, 4)] private string subtleHint;
            [SerializeField, TextArea(2, 4)] private string specificHint;
            [SerializeField, TextArea(2, 4)] private string directHint;

            internal ScreeningGoal Goal => goal;
            internal string Objective => objective;
            internal bool HasHints => !string.IsNullOrWhiteSpace(subtleHint);

            internal string HintAt(int level) => level switch
            {
                1 => subtleHint,
                2 => specificHint,
                _ => directHint
            };
        }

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
        [SerializeField] private Step[] guidance = Array.Empty<Step>();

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

        internal Step GuidanceFor(ScreeningGoal goal)
        {
            foreach (var step in guidance)
            {
                if (step.Goal == goal)
                    return step;
            }

            return null;
        }
    }
}
