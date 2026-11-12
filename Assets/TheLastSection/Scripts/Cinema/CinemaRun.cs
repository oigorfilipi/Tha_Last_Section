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

        public int Fragments { get; private set; }
        public bool HasKey { get; private set; }
        public int RequiredFragments => requiredFragments;
        public float RemainingSeconds { get; private set; }
        public RunResult Result { get; private set; } = RunResult.Playing;

        private void Awake()
        {
            RemainingSeconds = durationSeconds;
        }

        private void Update()
        {
            if (Result != RunResult.Playing)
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
            return true;
        }

        public bool TryCollectKey()
        {
            if (Result != RunResult.Playing || HasKey)
                return false;

            HasKey = true;
            return true;
        }

        public void TryExit()
        {
            if (Result == RunResult.Playing && Fragments == requiredFragments)
                Finish(RunResult.Won);
        }

        private void Finish(RunResult result)
        {
            Result = result;
            playerInteraction.enabled = false;
            playerController.enabled = false;
        }
    }
}
