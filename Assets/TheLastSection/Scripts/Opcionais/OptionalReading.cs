using UnityEngine;

namespace TheLastSection
{
    public sealed class OptionalReading : CinemaInteractable
    {
        [SerializeField] private string prompt;
        [SerializeField] private string title;
        [SerializeField, TextArea(2, 5)] private string[] pages;
        [SerializeField] private NpcRoutine speaker;
        [SerializeField] private SecretDefinition discovery;

        public override string Prompt => prompt;
        internal string Title => title;
        internal int PageCount => pages?.Length ?? 0;
        internal string PageAt(int index) => pages[index];
        internal NpcRoutine Speaker => speaker;
        internal void RecordDiscovery() => discovery?.Discover();

        public override void Interact() => PlayerOptionalActions.Current?.Read(this);
    }
}
