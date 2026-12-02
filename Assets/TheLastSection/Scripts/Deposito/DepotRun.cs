using UnityEngine;

namespace TheLastSection
{
    public enum DepotDocument { None, Opening, Diagram, Record, Hint }
    public enum DepotAction { Diagram, Reset, Record }

    public sealed class DepotRun : MonoBehaviour
    {
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private DepotCrateBay leftBay;
        [SerializeField] private DepotCrateBay rightBay;

        public bool HasDiagram { get; private set; }
        public bool IsComplete { get; private set; }
        public bool IsLeftBayParked => leftBay.IsParked;
        public bool IsRightBayParked => rightBay.IsParked;
        public bool HasBlockedBay => leftBay.IsBlocked || rightBay.IsBlocked;
        public bool HasWrongBay => leftBay.ContainsCrateFrom(rightBay) || rightBay.ContainsCrateFrom(leftBay);
        public int ParkedCount => (IsLeftBayParked ? 1 : 0) + (IsRightBayParked ? 1 : 0);
        public bool IsRouteOpen => ParkedCount == 2;
        public DepotDocument Document { get; private set; }

        private void Start()
        {
            Present(DepotDocument.Opening);
        }

        public void Interact(DepotAction action) => InteractWithGesture(action);

        internal LiaGesture? InteractWithGesture(DepotAction action)
        {
            if (Document != DepotDocument.None || IsComplete)
                return null;

            switch (action)
            {
                case DepotAction.Diagram when projector.CurrentEra == CinemaEra.Past:
                    HasDiagram = true;
                    Present(DepotDocument.Diagram);
                    break;
                case DepotAction.Reset when projector.CurrentEra == CinemaEra.Past:
                    leftBay.ResetCrate();
                    rightBay.ResetCrate();
                    return LiaGesture.Reach;
                case DepotAction.Record when IsRouteOpen && projector.CurrentEra == CinemaEra.Present:
                    IsComplete = true;
                    DepotProgress.RecordDiscovery();
                    PuzzleAchievementAttempt.Completed();
                    Present(DepotDocument.Record);
                    break;
            }
            return null;
        }

        public void ShowDiagram()
        {
            if (HasDiagram && Document == DepotDocument.None)
                Present(DepotDocument.Diagram);
        }

        public bool TryShowHint()
        {
            if (Document != DepotDocument.None || IsComplete)
                return false;

            Present(DepotDocument.Hint);
            return true;
        }

        public void CloseDocument()
        {
            if (Document != DepotDocument.None && !IsComplete)
                Present(DepotDocument.None);
        }

        private void Present(DepotDocument document)
        {
            Document = document;
            var playing = document == DepotDocument.None;
            playerInteraction.enabled = playing;
            playerController.enabled = playing;
            Cursor.lockState = playing ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !playing;
        }
    }
}
