using TMPro;
using UnityEngine;

namespace TheLastSection
{
    public sealed class SecretCache : CinemaInteractable
    {
        [SerializeField] private CompartmentRelease cover;
        [SerializeField] private TMP_Text[] labels;
        [SerializeField] private int[] combination = { 2, 1, 3 };

        private readonly int[] selection = { 1, 1, 1 };
        private bool opening;
        private float rejectedUntil;

        public override string Prompt => cover.IsOpen ? null : opening ? "A tampa está abrindo" :
            Time.time < rejectedUntil ? "Código incorreto. Confira as rodas." : "[E] Testar a combinação";

        internal int DigitAt(int index) => selection[index];
        internal bool CanAdjust => !opening && !cover.IsOpen;

        internal void Rotate(int index)
        {
            if (!CanAdjust)
                return;

            selection[index] = selection[index] % 3 + 1;
            labels[index].text = selection[index].ToString();
            rejectedUntil = 0f;
        }

        public override void Interact() => InteractWithGesture();

        internal override LiaGesture? InteractWithGesture()
        {
            if (!CanAdjust)
                return null;

            for (var index = 0; index < selection.Length; index++)
                if (selection[index] != combination[index])
                {
                    rejectedUntil = Time.time + 2f;
                    return LiaGesture.Press;
                }

            opening = true;
            cover.Open();
            return LiaGesture.Press;
        }

        // The lid clip calls this once it clears the opening.
        public void FinishOpening()
        {
            if (!opening)
                return;

            cover.RevealContents();
            opening = false;
            AchievementCatalog.RecordEvent(AchievementRule.HiddenCache);
        }
    }
}
