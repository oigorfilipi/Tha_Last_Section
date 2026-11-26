using System;
using UnityEngine;

namespace TheLastSection
{
    internal enum LobbyGoal { FindSources, FindProgram, FindReport, FindWitness, Compare, Review }

    [CreateAssetMenu(menuName = "The Last Section/Caso do saguão", fileName = "CasoSaguao")]
    public sealed class LobbyCase : ScriptableObject
    {
        [Serializable]
        internal sealed class Step
        {
            [SerializeField] private LobbyGoal goal;
            [SerializeField] private string objective;
            [SerializeField, TextArea(2, 4)] private string subtleHint;
            [SerializeField, TextArea(2, 4)] private string specificHint;
            [SerializeField, TextArea(2, 4)] private string directHint;

            internal LobbyGoal Goal => goal;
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
        [SerializeField] private string reportTitle;
        [SerializeField, TextArea(3, 8)] private string reportBody;
        [SerializeField] private string witnessTitle;
        [SerializeField, TextArea(3, 8)] private string witnessBody;
        [SerializeField] private string programTitle;
        [SerializeField, TextArea(3, 8)] private string programBody;
        [SerializeField] private string photoTitle;
        [SerializeField] private string photoCaption;
        [SerializeField] private string comparisonTitle;
        [SerializeField] private string recordTitle;
        [SerializeField, TextArea(3, 8)] private string recordBody;
        [SerializeField] private string receiptTitle;
        [SerializeField, TextArea(3, 8)] private string receiptBody;
        [SerializeField] private ScreeningCase screeningCase;
        [SerializeField] private Step[] guidance = Array.Empty<Step>();

        public string OpeningTitle => openingTitle;
        public string OpeningBody => openingBody;
        public string ReportTitle => reportTitle;
        public string ReportBody => reportBody;
        public string WitnessTitle => witnessTitle;
        public string WitnessBody => witnessBody;
        public string ProgramTitle => programTitle;
        public string ProgramBody => programBody;
        public string PhotoTitle => photoTitle;
        public string PhotoCaption => photoCaption;
        public string ComparisonTitle => comparisonTitle;
        public string RecordTitle => recordTitle;
        public string RecordBody => recordBody;
        public string ReceiptTitle => receiptTitle;
        public string ReceiptBody => receiptBody;
        public Texture2D WitnessPhoto => screeningCase.DeliveryImage;

        internal Step GuidanceFor(LobbyGoal goal)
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
