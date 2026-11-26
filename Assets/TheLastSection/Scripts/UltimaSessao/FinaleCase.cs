using System;
using UnityEngine;

namespace TheLastSection
{
    internal enum FinaleGoal { FindReel, Prepare, Mount, MissingReel, Screen, Retry }
    internal enum FinaleMask { None, Standard, Square, Widescreen }

    [CreateAssetMenu(menuName = "The Last Section/Caso da última sessão", fileName = "CasoUltimaSessao")]
    public sealed class FinaleCase : ScriptableObject
    {
        [Serializable]
        public sealed class Shot
        {
            [SerializeField] private Texture2D image;
            [SerializeField] private string title;
            [SerializeField, TextArea(2, 4)] private string line;
            [SerializeField, Min(1f)] private float seconds = 5f;

            public Texture2D Image => image;
            public string Title => title;
            public string Line => line;
            public float Seconds => seconds;
        }

        [Serializable]
        internal sealed class Step
        {
            [SerializeField] private FinaleGoal goal;
            [SerializeField] private string objective;
            [SerializeField, TextArea(2, 4)] private string subtleHint;
            [SerializeField, TextArea(2, 4)] private string specificHint;
            [SerializeField, TextArea(2, 4)] private string directHint;

            internal FinaleGoal Goal => goal;
            internal string Objective => objective;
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
        [SerializeField] private ArchiveCase archiveCase;
        [SerializeField, TextArea(2, 5)] private string projectionCue;
        [SerializeField] private FinaleMask screeningMask = FinaleMask.Widescreen;
        [SerializeField] private string endingTitle;
        [SerializeField, TextArea(3, 8)] private string endingBody;
        [SerializeField] private Shot[] shots;
        [SerializeField] private Step[] guidance = Array.Empty<Step>();

        public string OpeningTitle => openingTitle;
        public string OpeningBody => openingBody;
        public string CueTitle => cueTitle;
        public string CueBody => $"{archiveCase.RecordBody}\n\n{projectionCue}";
        public string EndingTitle => endingTitle;
        public string EndingBody => endingBody;
        public int ShotCount => shots.Length;
        public Texture2D EndingImage => ShotCount > 0 ? shots[ShotCount - 1].Image : null;
        public Shot ShotAt(int index) => shots[index];

        public string MaskPlate => $"MÁSCARAS\n1 · {FormatOf(FinaleMask.Standard)}   2 · {FormatOf(FinaleMask.Square)}   3 · {FormatOf(FinaleMask.Widescreen)}";
        public string ScreeningPlate => $"EXIBIR\nDEPOIMENTOS · {FormatOf(screeningMask)}";
        internal bool MatchesMask(FinaleMask mask) => mask != FinaleMask.None && mask == screeningMask;
        internal string HintAt(Step step, int level) =>
            step.HintAt(level)?.Replace("{mascara}", ((int)screeningMask).ToString());

        internal Step GuidanceFor(FinaleGoal goal)
        {
            foreach (var step in guidance)
            {
                if (step.Goal == goal)
                    return step;
            }

            return null;
        }

        private static string FormatOf(FinaleMask mask) => mask switch
        {
            FinaleMask.Standard => "4:3",
            FinaleMask.Square => "1:1",
            FinaleMask.Widescreen => "16:9",
            _ => string.Empty
        };
    }
}
