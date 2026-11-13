using System;
using UnityEngine;

namespace TheLastSection
{
    public enum AdministrationFile { Directive, Meter, Report }

    [CreateAssetMenu(menuName = "The Last Section/Caso da administração", fileName = "CasoAdministracao")]
    public sealed class AdministrationCase : ScriptableObject
    {
        [Serializable]
        private sealed class Document
        {
            public string title;
            [TextArea(3, 8)] public string body;
        }

        [SerializeField] private string openingTitle;
        [SerializeField, TextArea(3, 8)] private string openingBody;
        [SerializeField] private string boardTitle;
        [SerializeField] private string journalTitle;
        [SerializeField] private string recordTitle;
        [SerializeField, TextArea(3, 8)] private string recordBody;
        [SerializeField] private Document directive;
        [SerializeField] private Document meter;
        [SerializeField] private Document report;

        public string OpeningTitle => openingTitle;
        public string OpeningBody => openingBody;
        public string BoardTitle => boardTitle;
        public string JournalTitle => journalTitle;
        public string RecordTitle => recordTitle;
        public string RecordBody => recordBody;

        public string Title(AdministrationFile file) => GetDocument(file).title;
        public string Body(AdministrationFile file) => GetDocument(file).body;

        private Document GetDocument(AdministrationFile file) => file switch
        {
            AdministrationFile.Directive => directive,
            AdministrationFile.Meter => meter,
            AdministrationFile.Report => report,
            _ => throw new ArgumentOutOfRangeException(nameof(file))
        };
    }
}
