using UnityEngine;

namespace TheLastSection
{
    public enum CorridorDocument { None, Opening, Record }
    public enum CorridorStationAction { Flashlight, Record }

    public sealed class CorridorRun : MonoBehaviour
    {
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private PlayerFlashlight flashlight;
        [SerializeField] private Animator exitGate;
        [SerializeField] private CorridorMark[] route;

        public CorridorDocument Document { get; private set; }
        public int MarksRead { get; private set; }
        public int MarkCount => route.Length;
        public bool IsRouteOpen => MarksRead == MarkCount;
        public bool CanCollect => projector.CurrentEra == CinemaEra.Past && !flashlight.IsHeld;
        public string NextMarkHint => IsRouteOpen ? string.Empty : route[MarksRead].SearchHint;

        private void Start()
        {
            Present(CorridorDocument.Opening);
        }

        public bool CollectFlashlight()
        {
            if (Document != CorridorDocument.None || !CanCollect)
                return false;

            flashlight.Equip();
            return true;
        }

        public bool IsConfirmed(CorridorMark mark)
        {
            for (var index = 0; index < MarksRead; index++)
                if (route[index] == mark)
                    return true;

            return false;
        }

        public bool IsNext(CorridorMark mark)
        {
            return !IsRouteOpen && route[MarksRead] == mark;
        }

        public void ConfirmMark(CorridorMark mark)
        {
            if (Document != CorridorDocument.None || projector.CurrentEra != CinemaEra.Present ||
                !IsNext(mark) || !mark.IsLit)
                return;

            MarksRead++;
            if (IsRouteOpen)
                exitGate.Play("Abrir", 0, 0f);
        }

        public void ToggleFlashlight()
        {
            if (Document == CorridorDocument.None && Cursor.lockState == CursorLockMode.Locked)
                flashlight.Toggle();
        }

        public void ReadRecord()
        {
            if (Document != CorridorDocument.None || projector.CurrentEra != CinemaEra.Present || !IsRouteOpen)
                return;

            CorridorProgress.RecordDiscovery();
            Present(CorridorDocument.Record);
        }

        public void CloseOpening()
        {
            if (Document == CorridorDocument.Opening)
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
