using UnityEngine;

namespace TheLastSection
{
    public enum ArchiveView { None, Opening, Chart, Record }
    public enum ArchiveAction { Chart, Slot, Reader, Record }

    public sealed class ArchiveRun : MonoBehaviour
    {
        private static readonly int OpenState = Animator.StringToHash("Base Layer.Abrir");

        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private ArchiveCase caseData;
        [SerializeField] private ArchiveSlotDisplay[] pastSlots;
        [SerializeField] private ArchiveSlotDisplay[] presentSlots;
        [SerializeField] private Animator hatch;
        [SerializeField] private GameObject recoveredReel;

        private readonly ReelMarker[] layout = { ReelMarker.Circle, ReelMarker.Bar, ReelMarker.Triangle };
        private int selection = -1;

        public ArchiveView View { get; private set; }
        public bool HasChart { get; private set; }
        public bool IsOpen { get; private set; }
        public bool ReaderRejected { get; private set; }
        public bool InPast => projector.CurrentEra == CinemaEra.Past;
        public bool HasSelection => selection >= 0;
        public ReelMarker MarkerAt(int index) => layout[index];

        private void Start()
        {
            RefreshSlots();
            Show(ArchiveView.Opening);
        }

        public void Interact(ArchiveAction action, int slot)
        {
            if (View != ArchiveView.None)
                return;

            switch (action)
            {
                case ArchiveAction.Chart when InPast:
                    HasChart = true;
                    Show(ArchiveView.Chart);
                    break;
                case ArchiveAction.Slot when InPast && !IsOpen && slot >= 0 && slot < layout.Length:
                    ChooseSlot(slot);
                    break;
                case ArchiveAction.Reader when !InPast && HasChart && !IsOpen:
                    CheckLayout();
                    break;
                case ArchiveAction.Record when !InPast && IsOpen:
                    ArchiveProgress.RecordDiscovery();
                    Show(ArchiveView.Record);
                    break;
            }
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
            if (View == ArchiveView.Opening || View == ArchiveView.Chart)
                Show(ArchiveView.None);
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

            IsOpen = true;
            ReaderRejected = false;
            selection = -1;
            RefreshSlots();
            hatch.Play(OpenState, 0, 0f);
            recoveredReel.SetActive(true);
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
