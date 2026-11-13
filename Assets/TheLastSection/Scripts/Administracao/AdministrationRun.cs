using UnityEngine;

namespace TheLastSection
{
    public enum AdministrationView { None, Opening, File, Journal, Board, Record }
    public enum AdministrationAction { Directive, Meter, Report, Board, Record }

    public sealed class AdministrationRun : MonoBehaviour
    {
        private static readonly int OpenState = Animator.StringToHash("Base Layer.Abrir");
        private const int AllFiles = 0b111;

        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private Animator drawer;
        [SerializeField] private GameObject archiveNote;

        private int files;

        public AdministrationView View { get; private set; }
        public AdministrationFile OpenFile { get; private set; }
        public int FileCount { get; private set; }
        public int PlacedCount { get; private set; }
        public bool IncorrectOrder { get; private set; }
        public bool InPast => projector.CurrentEra == CinemaEra.Past;
        public bool HasAllFiles => files == AllFiles;
        public bool IsDrawerOpen => PlacedCount == 3;

        private void Start()
        {
            Show(AdministrationView.Opening);
        }

        public bool HasFile(AdministrationFile file) => (files & (1 << (int)file)) != 0;

        public void Interact(AdministrationAction action)
        {
            if (View != AdministrationView.None)
                return;

            switch (action)
            {
                case AdministrationAction.Directive when InPast:
                    ReadFile(AdministrationFile.Directive);
                    break;
                case AdministrationAction.Meter when !InPast:
                    ReadFile(AdministrationFile.Meter);
                    break;
                case AdministrationAction.Report when !InPast:
                    ReadFile(AdministrationFile.Report);
                    break;
                case AdministrationAction.Board when !InPast && HasAllFiles && !IsDrawerOpen:
                    Show(AdministrationView.Board);
                    break;
                case AdministrationAction.Record when !InPast && IsDrawerOpen:
                    AdministrationProgress.RecordDiscovery();
                    Show(AdministrationView.Record);
                    break;
            }
        }

        public void PlaceFile(int index)
        {
            if (View != AdministrationView.Board || InPast || index < 0 || index > 2 ||
                index < PlacedCount)
                return;

            IncorrectOrder = index != PlacedCount;
            if (IncorrectOrder)
            {
                PlacedCount = 0;
                return;
            }

            PlacedCount++;
            if (!IsDrawerOpen)
                return;

            drawer.Play(OpenState, 0, 0f);
            archiveNote.SetActive(true);
            CloseDocument();
        }

        public void ConsultJournal()
        {
            if (View == AdministrationView.Journal)
                CloseDocument();
            else if (View == AdministrationView.None && FileCount > 0)
                Show(AdministrationView.Journal);
        }

        public void CloseDocument()
        {
            if (View != AdministrationView.None && View != AdministrationView.Record)
                Show(AdministrationView.None);
        }

        private void ReadFile(AdministrationFile file)
        {
            if (!HasFile(file))
            {
                files |= 1 << (int)file;
                FileCount++;
            }

            OpenFile = file;
            Show(AdministrationView.File);
        }

        private void Show(AdministrationView view)
        {
            View = view;
            var playing = view == AdministrationView.None;
            playerInteraction.enabled = playing;
            playerController.enabled = playing;
            Cursor.lockState = playing ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !playing;
        }
    }
}
