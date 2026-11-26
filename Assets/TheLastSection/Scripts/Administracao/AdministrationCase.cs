using System;
using UnityEngine;

namespace TheLastSection
{
    public enum AdministrationFile { Directive, Meter, Report }
    public enum AdministrationConclusion { PlannedRemoval, PowerFailure, ReactiveOrder }
    internal enum AdministrationGoal { FindFiles, FindDirective, FindPresentFiles, OrderFiles, Explain, WaitForDrawer, ReadProtocol }

    [CreateAssetMenu(menuName = "The Last Section/Caso da administração", fileName = "CasoAdministracao")]
    public sealed class AdministrationCase : ScriptableObject
    {
        [Serializable]
        internal sealed class Step
        {
            [SerializeField] private AdministrationGoal goal;
            [SerializeField] private string objective;
            [SerializeField, TextArea(2, 4)] private string subtleHint;
            [SerializeField, TextArea(2, 4)] private string specificHint;
            [SerializeField, TextArea(2, 4)] private string directHint;

            internal AdministrationGoal Goal => goal;
            internal string Objective => objective;
            internal bool HasHints => !string.IsNullOrWhiteSpace(subtleHint);

            internal string HintAt(int level) => level switch
            {
                1 => subtleHint,
                2 => specificHint,
                _ => directHint
            };
        }

        [Serializable]
        private sealed class Document
        {
            public string title;
            [TextArea(3, 8)] public string body;
        }

        [SerializeField] private string openingTitle;
        [SerializeField, TextArea(3, 8)] private string openingBody;
        [SerializeField] private string boardTitle;
        [SerializeField] private string conclusionTitle;
        [SerializeField] private string plannedRemoval;
        [SerializeField] private string powerFailure;
        [SerializeField] private string reactiveOrder;
        [SerializeField] private AdministrationConclusion requiredConclusion;
        [SerializeField] private string journalTitle;
        [SerializeField] private string recordTitle;
        [SerializeField, TextArea(3, 8)] private string recordBody;
        [SerializeField] private Document directive;
        [SerializeField] private Document meter;
        [SerializeField] private Document report;
        [SerializeField] private Step[] guidance = Array.Empty<Step>();

        public string OpeningTitle => openingTitle;
        public string OpeningBody => openingBody;
        public string BoardTitle => boardTitle;
        public string ConclusionTitle => conclusionTitle;
        public AdministrationConclusion RequiredConclusion => requiredConclusion;
        public string JournalTitle => journalTitle;
        public string RecordTitle => recordTitle;
        public string RecordBody => recordBody;

        public string Title(AdministrationFile file) => GetDocument(file).title;
        public string Body(AdministrationFile file) => GetDocument(file).body;

        public string ConclusionText(AdministrationConclusion conclusion) => conclusion switch
        {
            AdministrationConclusion.PlannedRemoval => plannedRemoval,
            AdministrationConclusion.PowerFailure => powerFailure,
            AdministrationConclusion.ReactiveOrder => reactiveOrder,
            _ => throw new ArgumentOutOfRangeException(nameof(conclusion))
        };

        internal Step GuidanceFor(AdministrationGoal goal)
        {
            foreach (var step in guidance)
            {
                if (step.Goal == goal)
                    return step;
            }

            return null;
        }

        private Document GetDocument(AdministrationFile file) => file switch
        {
            AdministrationFile.Directive => directive,
            AdministrationFile.Meter => meter,
            AdministrationFile.Report => report,
            _ => throw new ArgumentOutOfRangeException(nameof(file))
        };
    }
}
