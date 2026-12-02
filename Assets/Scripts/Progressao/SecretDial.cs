using UnityEngine;

namespace TheLastSection
{
    public sealed class SecretDial : CinemaInteractable
    {
        [SerializeField] private SecretCache cache;
        [SerializeField, Range(0, 2)] private int index;

        public override string Prompt => cache.CanAdjust ? $"[E] Roda {index + 1} · {cache.DigitAt(index)}" : null;

        public override void Interact() => InteractWithGesture();

        internal override LiaGesture? InteractWithGesture()
        {
            if (!cache.CanAdjust)
                return null;

            cache.Rotate(index);
            return LiaGesture.Press;
        }
    }
}
