using UnityEngine;

namespace TheLastSection
{
    public enum ArchiveView { None, Opening, Chart, Record, Hint }
    public enum ArchiveAction { Chart, Slot, Reader, Record }

    public sealed class ArchiveRun : MonoBehaviour
    {
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private ArchiveCase caseData;
        [SerializeField] private ArchiveSlotDisplay[] pastSlots;
        [SerializeField] private ArchiveSlotDisplay[] presentSlots;
        [SerializeField] private CompartmentRelease hatch;

        private readonly ReelMarker[] layout = { ReelMarker.Circle, ReelMarker.Bar, ReelMarker.Triangle };
        private int selection = -1;
        private bool layoutAccepted;

        public ArchiveView View { get; private set; }
        public bool HasChart { get; private set; }
        public bool IsOpen => hatch.IsOpen;
        public bool IsOpening => layoutAccepted && !IsOpen;
        public bool ReaderRejected { get; private set; }
        public bool InPast => projector.CurrentEra == CinemaEra.Past;
        public bool HasSelection => selection >= 0;
        public bool IsSlotSelected(int slot) => selection == slot;
        public ReelMarker MarkerAt(int index) => layout[index];

        private void Start()
        {
            RefreshSlots();
            Show(ArchiveView.Opening);
        }

        public void Interact(ArchiveAction action, int slot) => InteractWithGesture(action, slot);

        internal LiaGesture? InteractWithGesture(ArchiveAction action, int slot)
        {
            if (View != ArchiveView.None)
                return null;

            switch (action)
            {
                case ArchiveAction.Chart when InPast:
                    HasChart = true;
                    Show(ArchiveView.Chart);
                    break;
                case ArchiveAction.Slot when InPast && !layoutAccepted && slot >= 0 && slot < layout.Length:
                    ChooseSlot(slot);
                    return LiaGesture.Reach;
                case ArchiveAction.Reader when !InPast && HasChart && !layoutAccepted:
                    CheckLayout();
                    return LiaGesture.Press;
                case ArchiveAction.Record when !InPast && IsOpen:
                    ArchiveProgress.RecordDiscovery();
                    PuzzleAchievementAttempt.Completed();
                    Show(ArchiveView.Record);
                    break;
            }
            return null;
        }

        public void ConsultChart()
        {
            if (View == ArchiveView.Chart)
                CloseDocument();
            else if (HasChart && View == ArchiveView.None)
                Show(ArchiveView.Chart);
        }

        public void CloseDocument()
        {
            if (View != ArchiveView.None && View != ArchiveView.Record)
                Show(ArchiveView.None);
        }

        public bool TryShowHint()
        {
            if (View != ArchiveView.None || IsOpening)
                return false;

            Show(ArchiveView.Hint);
            return true;
        }

        private void ChooseSlot(int slot)
        {
            if (!HasSelection)
            {
                selection = slot;
            }
            else
            {
                if (selection != slot)
                {
                    (layout[selection], layout[slot]) = (layout[slot], layout[selection]);
                    ReaderRejected = false;
                }
                selection = -1;
            }

            RefreshSlots();
        }

        private void CheckLayout()
        {
            if (!caseData.Matches(layout[0], layout[1], layout[2]))
            {
                ReaderRejected = true;
                return;
            }

            layoutAccepted = true;
            ReaderRejected = false;
            selection = -1;
            RefreshSlots();
            hatch.Open();
        }

        private void RefreshSlots()
        {
            for (var index = 0; index < layout.Length; index++)
            {
                pastSlots[index].Show(layout[index], selection == index);
                presentSlots[index].Show(layout[index], false);
            }
        }

        private void Show(ArchiveView view)
        {
            View = view;
            var playing = view == ArchiveView.None;
            playerInteraction.enabled = playing;
            playerController.enabled = playing;
            Cursor.lockState = playing ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !playing;
        }
    }
}
