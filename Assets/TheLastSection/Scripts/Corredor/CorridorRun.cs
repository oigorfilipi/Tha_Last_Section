using UnityEngine;

namespace TheLastSection
{
    public enum CorridorDocument { None, Opening, Record, RouteNote, Hint }
    public enum CorridorStationAction { Flashlight, Record, RouteNote }

    public sealed class CorridorRun : MonoBehaviour
    {
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private PlayerFlashlight flashlight;
        [SerializeField] private Animator exitGate;
        [SerializeField] private CorridorMark[] route;

        public CorridorDocument Document { get; private set; }
        public CorridorMark RejectedMark { get; private set; }
        public bool HasRouteNote { get; private set; }
        public int MarksRead { get; private set; }
        public int MarkCount => route.Length;
        public bool IsRouteOpen => MarksRead == MarkCount;
        public bool HasFlashlight => flashlight.IsOwned;
        public bool CanCollect => projector.CurrentEra == CinemaEra.Past && !HasFlashlight;

        private void Start()
        {
            Present(CorridorDocument.Opening);
        }

        public bool CollectFlashlight()
        {
            return Document == CorridorDocument.None && CanCollect && flashlight.TryCollect();
        }

        public bool IsConfirmed(CorridorMark mark)
        {
            for (var index = 0; index < MarksRead; index++)
                if (route[index] == mark)
                    return true;

            return false;
        }

        public void ConfirmMark(CorridorMark mark) => TryConfirmMark(mark);

        internal bool TryConfirmMark(CorridorMark mark)
        {
            if (Document != CorridorDocument.None || projector.CurrentEra != CinemaEra.Present ||
                IsRouteOpen || mark == null || IsConfirmed(mark) || !mark.IsLit)
                return false;

            if (route[MarksRead] != mark)
            {
                RejectedMark = mark;
                return true;
            }

            RejectedMark = null;
            MarksRead++;
            if (IsRouteOpen)
                exitGate.Play("Abrir", 0, 0f);
            return true;
        }

        public void ReadRecord()
        {
            if (Document != CorridorDocument.None || projector.CurrentEra != CinemaEra.Present || !IsRouteOpen)
                return;

            CorridorProgress.RecordDiscovery();
            PuzzleAchievementAttempt.Completed();
            AchievementCatalog.RecordEvent(AchievementRule.LitCorridor);
            Present(CorridorDocument.Record);
        }

        public void ReadRouteNote()
        {
            if (Document != CorridorDocument.None || projector.CurrentEra != CinemaEra.Past)
                return;

            HasRouteNote = true;
            Present(CorridorDocument.RouteNote);
        }

        public void ShowRouteNote()
        {
            if (HasRouteNote && Document == CorridorDocument.None)
                Present(CorridorDocument.RouteNote);
        }

        public bool TryShowHint()
        {
            if (Document != CorridorDocument.None)
                return false;

            Present(CorridorDocument.Hint);
            return true;
        }

        public void CloseDocument()
        {
            if (Document != CorridorDocument.None && Document != CorridorDocument.Record)
                Present(CorridorDocument.None);
        }

        private void Present(CorridorDocument document)
        {
            Document = document;
            var playing = document == CorridorDocument.None;
            playerInteraction.enabled = playing;
            playerController.enabled = playing;
            Cursor.lockState = playing ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !playing;
        }
    }
}
