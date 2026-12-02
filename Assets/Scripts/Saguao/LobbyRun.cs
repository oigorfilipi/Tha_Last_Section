using UnityEngine;

namespace TheLastSection
{
    public enum LobbyDocument { None, Opening, Report, Witness, Photo, Comparison, Record, Receipt, Program, Hint }
    public enum LobbyAction { Report, Witness, Compare, Receipt, Program }
    public enum LobbyConclusion { Continuation, Cancellation, Replacement }

    public sealed class LobbyRun : MonoBehaviour
    {
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private Animator witnessAnimator;

        private static readonly int ShowTicket = Animator.StringToHash("MostrarIngresso");

        internal const int RequiredSources = 3;
        private LobbyDocument hintReturn;

        public LobbyDocument Document { get; private set; }
        public bool HasReport { get; private set; }
        public bool HasWitness { get; private set; }
        public bool HasProgram { get; private set; }
        public bool IncorrectChoice { get; private set; }
        public bool InPast => projector.CurrentEra == CinemaEra.Past;
        public int SourceCount => (HasReport ? 1 : 0) + (HasWitness ? 1 : 0) + (HasProgram ? 1 : 0);
        public bool CanCompare => SourceCount == RequiredSources;

        private void Start()
        {
            Show(LobbyDocument.Opening);
        }

        public void Interact(LobbyAction action)
        {
            if (Document != LobbyDocument.None)
                return;

            switch (action)
            {
                case LobbyAction.Report when !InPast:
                    HasReport = true;
                    Show(LobbyDocument.Report);
                    break;
                case LobbyAction.Witness when InPast:
                    HasWitness = true;
                    if (witnessAnimator != null && witnessAnimator.isActiveAndEnabled)
                        witnessAnimator.SetTrigger(ShowTicket);
                    Show(LobbyDocument.Witness);
                    break;
                case LobbyAction.Receipt when InPast:
                    Show(LobbyDocument.Receipt);
                    break;
                case LobbyAction.Program:
                    HasProgram = true;
                    Show(LobbyDocument.Program);
                    break;
                case LobbyAction.Compare when !InPast && CanCompare:
                    IncorrectChoice = false;
                    Show(LobbyDocument.Comparison);
                    break;
            }
        }

        public void ConsultPhoto()
        {
            if (Document == LobbyDocument.Photo)
                CloseDocument();
            else if (Document == LobbyDocument.None)
                Show(LobbyDocument.Photo);
        }

        public void SelectConclusion(int option)
        {
            if (Document != LobbyDocument.Comparison || InPast || !CanCompare)
                return;

            if ((LobbyConclusion)option != LobbyConclusion.Replacement)
            {
                IncorrectChoice = true;
                return;
            }

            IncorrectChoice = false;
            LobbyProgress.RecordDiscovery();
            PuzzleAchievementAttempt.Completed();
            Show(LobbyDocument.Record);
        }

        public void CloseDocument()
        {
            if (Document == LobbyDocument.Hint)
                Show(hintReturn);
            else if (Document != LobbyDocument.None && Document != LobbyDocument.Record)
                Show(LobbyDocument.None);
        }

        public bool TryShowHint()
        {
            if (Document != LobbyDocument.None && Document != LobbyDocument.Comparison)
                return false;

            hintReturn = Document;
            Show(LobbyDocument.Hint);
            return true;
        }

        private void Show(LobbyDocument document)
        {
            Document = document;
            var playing = document == LobbyDocument.None;
            playerInteraction.enabled = playing;
            playerController.enabled = playing;
            Cursor.lockState = playing ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !playing;
        }
    }
}
