using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class CinemaClue : CinemaInteractable
    {
        [SerializeField] private string title;
        [SerializeField, TextArea(3, 8)] private string content;
        [SerializeField] private CinemaReadingPanel reader;

        public string Title => title;
        public string Content => content;
        public override string Prompt => "[E] Examinar programa";

        public override void Interact()
        {
            reader.ShowClue(this);
        }
    }
}
