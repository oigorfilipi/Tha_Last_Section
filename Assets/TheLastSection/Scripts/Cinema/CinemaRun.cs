using System;
using UnityEngine;

namespace TheLastSection
{
    public enum RunResult
    {
        Playing,
        Won,
        Lost
    }

    public sealed class CinemaRun : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float durationSeconds = 180f;
        [SerializeField, Min(1)] private int requiredFragments = 2;
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private PlayerInteraction playerInteraction;

        public event Action KeyCollected;
        public event Action FragmentCollected;
        public event Action<RunResult> Finished;

        public int Fragments { get; private set; }
        public bool HasKey { get; private set; }
        public bool HasReadIncident { get; private set; }
        public CinemaClue DiscoveredClue { get; private set; }
        public bool IsReading { get; private set; }
        public bool HasStartedCountdown { get; private set; }
        public bool HasRestoredProjection { get; private set; }
        public bool CanUseProjectionPanel => Result == RunResult.Playing && HasStartedCountdown &&
            !IsReading && DiscoveredClue != null && !HasRestoredProjection;
        public int RequiredFragments => requiredFragments;
        public float RemainingSeconds { get; private set; }
        public RunResult Result { get; private set; } = RunResult.Playing;

        private void Awake()
        {
            RemainingSeconds = durationSeconds;
        }

        private void Update()
        {
            if (PauseMenu.IsPaused || Result != RunResult.Playing || IsReading || !HasStartedCountdown)
                return;

            RemainingSeconds = Mathf.Max(0f, RemainingSeconds - Time.deltaTime);
            if (RemainingSeconds <= 0f)
                Finish(RunResult.Lost);
        }

        public bool TryCollectFragment()
        {
            if (Result != RunResult.Playing || Fragments >= requiredFragments)
                return false;

            Fragments++;
            FragmentCollected?.Invoke();
            return true;
        }

        public bool TryCollectKey()
        {
            if (Result != RunResult.Playing || HasKey)
                return false;

            HasKey = true;
            KeyCollected?.Invoke();
            return true;
        }

        public bool TryBeginReading(CinemaClue clue = null)
        {
            if (Result != RunResult.Playing || IsReading)
                return false;

            if (clue != null)
            {
                if (clue.Kind == CinemaClueKind.Incident)
                    HasReadIncident = true;
                else
                    DiscoveredClue = clue;
            }

            IsReading = true;
            SetPlayerControl(false);
            return true;
        }

        public bool TryEndReading()
        {
            if (Result != RunResult.Playing || !IsReading)
                return false;

            IsReading = false;
            SetPlayerControl(true);
            return true;
        }

        public void StartCountdown()
        {
            if (Result == RunResult.Playing)
                HasStartedCountdown = true;
        }

        public bool TryRestoreProjection()
        {
            if (!CanUseProjectionPanel)
                return false;

            HasRestoredProjection = true;
            return true;
        }

        public void TryExit()
        {
            if (Result == RunResult.Playing && Fragments == requiredFragments && HasRestoredProjection)
                Finish(RunResult.Won);
        }

        private void Finish(RunResult result)
        {
            Result = result;
            IsReading = false;
            SetPlayerControl(false);
            if (result == RunResult.Won)
            {
                PhaseOneProgress.RecordVictory(HasReadIncident);
                PuzzleAchievementAttempt.Completed();
            }

            Finished?.Invoke(result);
        }

        private void SetPlayerControl(bool enabled)
        {
            playerInteraction.enabled = enabled;
            playerController.enabled = enabled;
        }
    }
}
