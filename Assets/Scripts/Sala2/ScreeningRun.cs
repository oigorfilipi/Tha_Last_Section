using UnityEngine;

namespace TheLastSection
{
    public enum ScreeningDocument { None, Opening, Cue, Record, Hint }
    public enum ScreeningAction { Cue, Lens, Frame, Project, Record }

    public sealed class ScreeningRun : MonoBehaviour
    {
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private ScreeningProjection projection;

        public ScreeningDocument Document { get; private set; }
        public bool HasCue { get; private set; }
        public bool InPast => projector.CurrentEra == CinemaEra.Past;
        public bool HasImage => projection.Result == ScreeningResult.Recovered;
        public bool IsRevealing => projection.Result == ScreeningResult.Revealing;

        private void Start()
        {
            Show(ScreeningDocument.Opening);
        }

        public void Interact(ScreeningAction action) => InteractWithGesture(action);

        internal LiaGesture? InteractWithGesture(ScreeningAction action)
        {
            if (Document != ScreeningDocument.None)
                return null;

            if (InPast)
            {
                if (action == ScreeningAction.Cue)
                {
                    HasCue = true;
                    Show(ScreeningDocument.Cue);
                }
                return null;
            }

            if (IsRevealing)
                return null;

            if (HasImage)
            {
                if (action == ScreeningAction.Record)
                {
                    ScreeningProgress.RecordDiscovery();
                    PuzzleAchievementAttempt.Completed();
                    Show(ScreeningDocument.Record);
                }
                return null;
            }

            switch (action)
            {
                case ScreeningAction.Lens:
                    projection.StepLens();
                    return LiaGesture.Press;
                case ScreeningAction.Frame:
                    projection.StepFrame();
                    return LiaGesture.Press;
                case ScreeningAction.Project when HasCue:
                    projection.Project();
                    return LiaGesture.Press;
                default:
                    return null;
            }
        }

        public void ConsultCue()
        {
            if (Document == ScreeningDocument.Cue)
                CloseDocument();
            else if (HasCue && Document == ScreeningDocument.None)
                Show(ScreeningDocument.Cue);
        }

        public void CloseDocument()
        {
            if (Document != ScreeningDocument.None && Document != ScreeningDocument.Record)
                Show(ScreeningDocument.None);
        }

        public bool TryShowHint()
        {
            if (Document != ScreeningDocument.None || IsRevealing)
                return false;

            Show(ScreeningDocument.Hint);
            return true;
        }

        private void Show(ScreeningDocument document)
        {
            Document = document;
            var playing = document == ScreeningDocument.None;
            playerInteraction.enabled = playing;
            playerController.enabled = playing;
            Cursor.lockState = playing ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !playing;
        }
    }
}
