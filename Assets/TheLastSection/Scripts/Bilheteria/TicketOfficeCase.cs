using UnityEngine;

namespace TheLastSection
{
    [CreateAssetMenu(menuName = "The Last Section/Caso da bilheteria", fileName = "CasoBilheteria")]
    public sealed class TicketOfficeCase : ScriptableObject
    {
        [SerializeField] private string openingTitle;
        [SerializeField, TextArea(3, 8)] private string openingBody;
        [SerializeField] private string ticketTitle;
        [SerializeField, TextArea(3, 8)] private string ticketBody;
        [SerializeField] private string mapTitle;
        [SerializeField, TextArea(3, 8)] private string mapBody;
        [SerializeField] private string recordTitle;
        [SerializeField, TextArea(3, 8)] private string recordBody;
        [SerializeField] private DrawerPosition solution = DrawerPosition.Center;

        public string OpeningTitle => openingTitle;
        public string OpeningBody => openingBody;
        public string TicketTitle => ticketTitle;
        public string TicketBody => ticketBody;
        public string MapTitle => mapTitle;
        public string MapBody => mapBody;
        public string RecordTitle => recordTitle;
        public string RecordBody => recordBody;
        public DrawerPosition Solution => solution;
    }
}
