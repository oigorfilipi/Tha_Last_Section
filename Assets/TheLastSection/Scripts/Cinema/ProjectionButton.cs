using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class ProjectionButton : CinemaInteractable
    {
        [SerializeField] private ProjectionPanel panel;
        [SerializeField] private ProjectionSymbol symbol;
        [SerializeField] private string symbolName;

        public override string Prompt => panel.IsSolved ? "Painel ajustado" : "[E] " + symbolName;

        public override void Interact() => panel.Submit(symbol);

        internal override LiaGesture? InteractWithGesture() =>
            panel.TrySubmit(symbol) ? LiaGesture.Press : null;
    }
}
