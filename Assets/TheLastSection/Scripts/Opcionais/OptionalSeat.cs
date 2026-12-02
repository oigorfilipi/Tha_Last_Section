using UnityEngine;

namespace TheLastSection
{
    public sealed class OptionalSeat : CinemaInteractable
    {
        [SerializeField] private Transform seat;
        [SerializeField] private Transform eye;
        [SerializeField] private Transform exit;

        internal Transform Seat => seat;
        internal Transform Eye => eye;
        internal Transform Exit => exit;

        public override string Prompt => "[E] Sentar";
        public override void Interact() => PlayerOptionalActions.Current?.Sit(this);
    }
}
