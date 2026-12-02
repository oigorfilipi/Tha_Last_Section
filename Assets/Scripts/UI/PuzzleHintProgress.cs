using System.Collections.Generic;
using UnityEngine;

namespace TheLastSection
{
    internal sealed class PuzzleHintProgress<T> where T : class
    {
        private const int LastLevel = 3;
        private readonly Dictionary<T, int> levels = new();
        private int lastRevealFrame = -1;

        internal T Current { get; private set; }
        internal int Level => Current != null && levels.TryGetValue(Current, out var level) ? level : 1;
        internal string Heading => $"Dica {Level}/{LastLevel}";
        internal bool HasMore => Current != null && Level < LastLevel;

        internal void Open(T step)
        {
            Current = step;
            PuzzleAchievementAttempt.OpenedHint();
            lastRevealFrame = Time.frameCount;
        }

        internal void Close() => Current = null;

        internal bool RevealNext()
        {
            if (!HasMore || lastRevealFrame == Time.frameCount)
                return false;

            levels[Current] = Level + 1;
            lastRevealFrame = Time.frameCount;
            return true;
        }
    }
}
