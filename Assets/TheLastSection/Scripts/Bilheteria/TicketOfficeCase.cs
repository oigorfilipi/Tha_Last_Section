using System;
using UnityEngine;

namespace TheLastSection
{
    internal enum TicketOfficeGoal
    {
        FindTicket,
        FindMap,
        LocateDrawer,
        WaitForDrawer,
        RecoverRecord
    }

    [CreateAssetMenu(menuName = "The Last Section/Caso da bilheteria", fileName = "CasoBilheteria")]
    public sealed class TicketOfficeCase : ScriptableObject
    {
        [Serializable]
        internal sealed class Step
        {
            [SerializeField] private TicketOfficeGoal goal;
            [SerializeField] private string objective;
            [SerializeField, TextArea(2, 4)] private string subtleHint;
            [SerializeField, TextArea(2, 4)] private string specificHint;
            [SerializeField, TextArea(2, 4)] private string directHint;

            internal TicketOfficeGoal Goal => goal;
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
        [SerializeField] private string ticketTitle;
        [SerializeField, TextArea(3, 8)] private string ticketBody;
        [SerializeField] private string mapTitle;
        [SerializeField, TextArea(3, 8)] private string mapBody;
        [SerializeField] private string recordTitle;
        [SerializeField, TextArea(3, 8)] private string recordBody;
        [SerializeField] private DrawerPosition solution = DrawerPosition.Center;
        [SerializeField] private Step[] guidance = Array.Empty<Step>();

        public string OpeningTitle => openingTitle;
        public string OpeningBody => openingBody;
        public string TicketTitle => ticketTitle;
        public string TicketBody => ticketBody;
        public string MapTitle => mapTitle;
        public string MapBody => mapBody;
        public string RecordTitle => recordTitle;
        public string RecordBody => recordBody;
        public DrawerPosition Solution => solution;

        internal Step GuidanceFor(TicketOfficeGoal goal)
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
