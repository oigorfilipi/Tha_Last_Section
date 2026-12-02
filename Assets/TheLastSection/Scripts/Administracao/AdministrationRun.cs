using UnityEngine;

namespace TheLastSection
{
    public enum AdministrationView { None, Opening, File, Journal, Board, Record, Hint }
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
        [SerializeField] private GameObject archiveReadingMark;
        [SerializeField] private AdministrationCase caseData;

        private int files;
        private bool conclusionConfirmed;
        private AdministrationView referenceReturn;

        public AdministrationView View { get; private set; }
        public AdministrationFile OpenFile { get; private set; }
        public int FileCount { get; private set; }
        public int PlacedCount { get; private set; }
        public bool IncorrectOrder { get; private set; }
        public bool IncorrectConclusion { get; private set; }
        public bool InPast => projector.CurrentEra == CinemaEra.Past;
        public bool HasAllFiles => files == AllFiles;
        public bool IsDrawerOpen => archiveNote.activeSelf;
        public bool IsChoosingConclusion => PlacedCount == 3 && !conclusionConfirmed;
        public bool IsOpeningDrawer => conclusionConfirmed && !IsDrawerOpen;

        private void Start()
        {
            Show(AdministrationView.Opening);
        }

        private void LateUpdate()
        {
            if (PauseMenu.IsPaused || InPast || !IsOpeningDrawer)
                return;

            var state = drawer.GetCurrentAnimatorStateInfo(0);
            if (state.fullPathHash != OpenState || state.normalizedTime < 1f)
                return;

            archiveNote.SetActive(true);
            if (archiveReadingMark != null)
                archiveReadingMark.SetActive(true);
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
                case AdministrationAction.Board when !InPast && HasAllFiles && !conclusionConfirmed:
                    Show(AdministrationView.Board);
                    break;
                case AdministrationAction.Record when !InPast && archiveNote.activeInHierarchy:
                    AdministrationProgress.RecordDiscovery();
                    PuzzleAchievementAttempt.Completed();
                    Show(AdministrationView.Record);
                    break;
            }
        }

        public void SelectBoardOption(int index)
        {
            if (View != AdministrationView.Board || InPast || index < 0 || index > 2 || conclusionConfirmed)
                return;

            if (!IsChoosingConclusion)
            {
                PlaceFile(index);
                return;
            }

            IncorrectConclusion = (AdministrationConclusion)index != caseData.RequiredConclusion;
            if (IncorrectConclusion)
                return;

            conclusionConfirmed = true;
            drawer.Play(OpenState, 0, 0f);
            CloseDocument();
        }

        private void PlaceFile(int index)
        {
            if (index < PlacedCount)
                return;

            IncorrectOrder = index != PlacedCount;
            if (IncorrectOrder)
            {
                PlacedCount = 0;
                return;
            }

            PlacedCount++;
        }

        public void ConsultJournal()
        {
            if (View == AdministrationView.Journal)
                CloseDocument();
            else if ((View == AdministrationView.None || View == AdministrationView.Board) && FileCount > 0)
            {
                referenceReturn = View;
                Show(AdministrationView.Journal);
            }
        }

        public bool TryShowHint()
        {
            if ((View != AdministrationView.None && View != AdministrationView.Board) || IsOpeningDrawer)
                return false;

            referenceReturn = View;
            Show(AdministrationView.Hint);
            return true;
        }

        public void CloseDocument()
        {
            if (View == AdministrationView.Journal || View == AdministrationView.Hint)
                Show(referenceReturn);
            else if (View != AdministrationView.None && View != AdministrationView.Record)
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
