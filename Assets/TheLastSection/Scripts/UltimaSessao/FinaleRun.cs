using UnityEngine;

namespace TheLastSection
{
    public enum FinaleView { None, Opening, Cue, Screening, Ending }
    public enum FinaleAction { Collect, Align, MountA, MountB, Start }

    public sealed class FinaleRun : MonoBehaviour
    {
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private FinaleScreening screening;
        [SerializeField] private GameObject storedReel;
        [SerializeField] private GameObject pastAlignmentIndicator;
        [SerializeField] private GameObject presentAlignmentIndicator;
        [SerializeField] private GameObject mountedA;
        [SerializeField] private GameObject mountedB;

        public FinaleView View { get; private set; }
        public bool HasReelA { get; private set; }
        public bool HasReelB => ArchiveProgress.HasRecord;
        public bool IsAligned { get; private set; }
        public bool HasMountedA { get; private set; }
        public bool HasMountedB { get; private set; }
        public bool InPast => projector.CurrentEra == CinemaEra.Past;
        public bool CanScreen => IsAligned && HasMountedA && HasMountedB;

        private void Start()
        {
            Show(FinaleView.Opening);
        }

        public void Interact(FinaleAction action)
        {
            if (View != FinaleView.None)
                return;

            switch (action)
            {
                case FinaleAction.Collect when InPast && !HasReelA:
                    HasReelA = true;
                    storedReel.SetActive(false);
                    break;
                case FinaleAction.Align when InPast && !IsAligned:
                    IsAligned = true;
                    pastAlignmentIndicator.SetActive(true);
                    presentAlignmentIndicator.SetActive(true);
                    break;
                case FinaleAction.MountA when !InPast && HasReelA && !HasMountedA:
                    HasMountedA = true;
                    mountedA.SetActive(true);
                    break;
                case FinaleAction.MountB when !InPast && HasMountedA && HasReelB && !HasMountedB:
                    HasMountedB = true;
                    mountedB.SetActive(true);
                    break;
                case FinaleAction.Start when !InPast && CanScreen:
                    Show(FinaleView.Screening);
                    screening.Begin();
                    break;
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
            if (View == FinaleView.Opening || View == FinaleView.Cue)
                Show(FinaleView.None);
        }

        public void CompleteScreening()
        {
            if (View != FinaleView.Screening)
                return;

            FinaleProgress.RecordDiscovery();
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
