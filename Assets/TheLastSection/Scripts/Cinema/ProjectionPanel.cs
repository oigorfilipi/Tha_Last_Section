using System;
using UnityEngine;

namespace TheLastSection
{
    public enum ProjectionSymbol
    {
        Star,
        Circle,
        Moon
    }

    public sealed class ProjectionPanel : MonoBehaviour
    {
        public const int SequenceLength = 3;
        private static readonly int OpenState = Animator.StringToHash("Base Layer.Abrir");

        [SerializeField] private CinemaRun run;
        [SerializeField] private ProjectionSymbol first = ProjectionSymbol.Star;
        [SerializeField] private ProjectionSymbol second = ProjectionSymbol.Circle;
        [SerializeField] private ProjectionSymbol third = ProjectionSymbol.Moon;
        [SerializeField] private Animator compartmentAnimator;
        [SerializeField] private BoxCollider compartmentCover;
        [SerializeField] private GameObject compartmentContents;

        public event Action SequenceRejected;
        public event Action ProjectionRestored;

        public int AcceptedSymbols { get; private set; }
        public bool LastInputWasWrong { get; private set; }
        public bool IsSolved => run.HasRestoredProjection;

        public void Submit(ProjectionSymbol symbol)
        {
            if (!run.CanUseProjectionPanel)
                return;

            var expected = AcceptedSymbols switch
            {
                0 => first,
                1 => second,
                _ => third
            };

            LastInputWasWrong = symbol != expected;
            if (LastInputWasWrong)
            {
                AcceptedSymbols = 0;
                SequenceRejected?.Invoke();
                return;
            }

            AcceptedSymbols++;
            if (AcceptedSymbols != SequenceLength || !run.TryRestoreProjection())
                return;

            compartmentAnimator.Play(OpenState, 0, 0f);
            compartmentCover.enabled = false;
            compartmentContents.SetActive(true);
            ProjectionRestored?.Invoke();
        }
    }
}
