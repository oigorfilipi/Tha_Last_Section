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

        [SerializeField] private CinemaRun run;
        [SerializeField] private ProjectionSymbol first = ProjectionSymbol.Star;
        [SerializeField] private ProjectionSymbol second = ProjectionSymbol.Circle;
        [SerializeField] private ProjectionSymbol third = ProjectionSymbol.Moon;
        [SerializeField] private CompartmentRelease compartment;

        public event Action SequenceRejected;
        public event Action ProjectionRestored;

        public int AcceptedSymbols { get; private set; }
        public bool LastInputWasWrong { get; private set; }
        public bool IsSolved => run.HasRestoredProjection;
        public bool IsCompartmentOpen => compartment.IsOpen;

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

            compartment.Open();
            ProjectionRestored?.Invoke();
        }
    }
}
