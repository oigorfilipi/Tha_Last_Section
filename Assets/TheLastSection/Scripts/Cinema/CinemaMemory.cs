using UnityEngine;

namespace TheLastSection
{
    [CreateAssetMenu(menuName = "The Last Section/Memória", fileName = "MemoriaCabine")]
    public sealed class CinemaMemory : ScriptableObject
    {
        [SerializeField] private string title;
        [SerializeField, TextArea(3, 8)] private string body;
        [SerializeField] private string incidentTitle;
        [SerializeField, TextArea(3, 8)] private string incidentBody;

        public string Title => title;
        public string Body => body;
        public string IncidentTitle => incidentTitle;
        public string IncidentBody => incidentBody;
    }
}
