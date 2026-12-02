using UnityEngine;

namespace TheLastSection
{
    public enum FinaleView { None, Opening, Cue, Screening, Ending, Hint }
    public enum FinaleAction { Collect, Align, MountA, MountB, Start }

    public sealed class FinaleRun : MonoBehaviour
    {
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private FinaleScreening screening;
        [SerializeField] private FinaleCase caseData;
        [SerializeField] private GameObject storedReel;
        [SerializeField] private GameObject pastAlignmentIndicator;
        [SerializeField] private GameObject presentAlignmentIndicator;
        [SerializeField] private GameObject mountedA;
        [SerializeField] private GameObject mountedB;

        public FinaleView View { get; private set; }
        public bool HasReelA { get; private set; }
        public bool HasReelB => ArchiveProgress.HasRecord;
        internal FinaleMask Mask { get; private set; }
        public bool IsAligned => caseData.MatchesMask(Mask);
        public bool ProjectionRejected { get; private set; }
        public bool HasMountedA { get; private set; }
        public bool HasMountedB { get; private set; }
        public bool InPast => projector.CurrentEra == CinemaEra.Past;
        public bool CanScreen => IsAligned && HasMountedA && HasMountedB;

        private void Start()
        {
            Show(FinaleView.Opening);
        }

        public void Interact(FinaleAction action) => InteractWithGesture(action);

        internal LiaGesture? InteractWithGesture(FinaleAction action)
        {
            if (View != FinaleView.None)
                return null;

            switch (action)
            {
                case FinaleAction.Collect when InPast && !HasReelA:
                    HasReelA = true;
                    storedReel.SetActive(false);
                    return LiaGesture.Collect;
                case FinaleAction.Align when InPast:
                    Mask = Mask == FinaleMask.Widescreen ? FinaleMask.Standard : Mask + 1;
                    ProjectionRejected = false;
                    pastAlignmentIndicator.SetActive(true);
                    presentAlignmentIndicator.SetActive(IsAligned);
                    return LiaGesture.Press;
                case FinaleAction.MountA when !InPast && HasReelA && !HasMountedA:
                    HasMountedA = true;
                    mountedA.SetActive(true);
                    return LiaGesture.Reach;
                case FinaleAction.MountB when !InPast && HasMountedA && HasReelB && !HasMountedB:
                    HasMountedB = true;
                    mountedB.SetActive(true);
                    return LiaGesture.Reach;
                case FinaleAction.Start when !InPast && HasMountedA && HasMountedB:
                    ProjectionRejected = !IsAligned;
                    if (!CanScreen)
                        return LiaGesture.Press;

                    Show(FinaleView.Screening);
                    screening.Begin();
                    return null;
                default:
                    return null;
            }
        }

        public void ConsultCue()
        {
            if (View == FinaleView.Cue)
                CloseDocument();
            else if (View == FinaleView.None && HasReelB)
                Show(FinaleView.Cue);
        }

        public void CloseDocument()
        {
            if (View == FinaleView.Opening || View == FinaleView.Cue || View == FinaleView.Hint)
                Show(FinaleView.None);
        }

        internal bool TryShowHint()
        {
            if (View != FinaleView.None)
                return false;

            Show(FinaleView.Hint);
            return true;
        }

        public void CompleteScreening()
        {
            if (View != FinaleView.Screening)
                return;

            FinaleProgress.RecordDiscovery();
            PuzzleAchievementAttempt.Completed();
            Show(FinaleView.Ending);
        }

        private void Show(FinaleView view)
        {
            View = view;
            var playing = view == FinaleView.None;
            var reading = view != FinaleView.Screening && !playing;
            playerInteraction.enabled = playing;
            playerController.enabled = playing;
            Cursor.lockState = reading ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = reading;
        }
    }
}
