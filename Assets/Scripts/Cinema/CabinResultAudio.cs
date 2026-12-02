using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CinemaRun))]
    public sealed class CabinResultAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource source;
        [SerializeField] private AudioClip victoryClip;
        [SerializeField] private AudioClip defeatClip;
        [SerializeField, Range(0f, 1f)] private float gain = 0.78f;

        private CinemaRun run;

        private void Awake()
        {
            run = GetComponent<CinemaRun>();
        }

        private void OnEnable()
        {
            run.Finished += PlayResult;
        }

        private void OnDisable()
        {
            run.Finished -= PlayResult;
        }

        private void PlayResult(RunResult result)
        {
            var clip = result == RunResult.Won ? victoryClip : defeatClip;
            if (source != null && clip != null)
                source.PlayOneShot(clip, gain);
        }
    }
}
