using UnityEngine;

namespace TheLastSection
{
    public enum CinemaClueKind
    {
        Programme,
        Incident
    }

    [RequireComponent(typeof(BoxCollider))]
    public sealed class CinemaClue : CinemaInteractable
    {
        [SerializeField] private string title;
        [SerializeField, TextArea(3, 8)] private string content;
        [SerializeField] private CinemaReadingPanel reader;
        [SerializeField] private CinemaClueKind kind;
        [SerializeField] private string interactionPrompt = "[E] Examinar programa";
        [SerializeField] private CinemaMemory incidentSource;

        public CinemaClueKind Kind => kind;
        public string Title => incidentSource != null ? incidentSource.IncidentTitle : title;
        public string Content => incidentSource != null ? incidentSource.IncidentBody : content;
        public override string Prompt => interactionPrompt;

        public override void Interact()
        {
            reader.ShowClue(this);
        }
    }
}
