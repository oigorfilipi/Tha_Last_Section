using UnityEngine;
using UnityEngine.UI;

namespace TheLastSection
{
    public enum ScreeningResult { None, WrongFrame, OutOfFocus, Recovered, Revealing }

    public sealed class ScreeningProjection : MonoBehaviour
    {
        private static readonly int RevealState = Animator.StringToHash("Base Layer.Revelar");
        private static readonly int VisibleState = Animator.StringToHash("Base Layer.Visivel");

        [SerializeField] private ScreeningCase caseData;
        [SerializeField] private RawImage screen;
        [SerializeField] private CanvasGroup screenOpacity;
        [SerializeField] private Animator screenAnimator;
        [SerializeField] private Animator shutter;
        [SerializeField] private GameObject record;

        public FilmLens Lens { get; private set; } = FilmLens.Lens35;
        public FilmFrame Frame { get; private set; } = FilmFrame.Frame12;
        public ScreeningResult Result { get; private set; }

        public void StepLens()
        {
            Lens = Lens switch
            {
                FilmLens.Lens35 => FilmLens.Lens50,
                FilmLens.Lens50 => FilmLens.Lens85,
                _ => FilmLens.Lens35
            };
            ClearScreen();
        }

        public void StepFrame()
        {
            Frame = Frame switch
            {
                FilmFrame.Frame12 => FilmFrame.Frame17,
                FilmFrame.Frame17 => FilmFrame.Frame23,
                _ => FilmFrame.Frame12
            };
            ClearScreen();
        }

        public void Project()
        {
            if (Frame != caseData.RequiredFrame)
            {
                Result = ScreeningResult.WrongFrame;
                screen.texture = caseData.AlternateImage;
            }
            else if (Lens != caseData.RequiredLens)
            {
                Result = ScreeningResult.OutOfFocus;
                screen.texture = caseData.BlurredImage;
            }
            else
            {
                Result = ScreeningResult.Revealing;
                screen.texture = caseData.DeliveryImage;
            }

            var revealing = Result == ScreeningResult.Revealing;
            screenOpacity.alpha = revealing ? 0f : 1f;
            screenAnimator.Play(revealing ? RevealState : VisibleState, 0, 0f);
            screen.enabled = true;
            shutter.Play("Abrir", 0, 0f);
        }

        // Called by RevelarFotogramaSala2 near the end of the reveal.
        public void CompleteReveal()
        {
            if (Result != ScreeningResult.Revealing)
                return;

            Result = ScreeningResult.Recovered;
            record.SetActive(true);
        }

        private void ClearScreen()
        {
            Result = ScreeningResult.None;
            screen.enabled = false;
        }
    }
}
