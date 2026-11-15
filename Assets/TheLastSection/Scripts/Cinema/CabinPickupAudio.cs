using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CinemaRun), typeof(AudioSource))]
    public sealed class CabinPickupAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip keyClip;
        [SerializeField] private AudioClip fragmentClip;
        [SerializeField, Range(0f, 1f)] private float keyGain = 0.72f;
        [SerializeField, Range(0f, 1f)] private float fragmentGain = 0.64f;

        private CinemaRun run;
        private AudioSource source;

        private void Awake()
        {
            run = GetComponent<CinemaRun>();
            source = GetComponent<AudioSource>();
        }

        private void OnEnable()
        {
            run.KeyCollected += PlayKey;
            run.FragmentCollected += PlayFragment;
        }

        private void OnDisable()
        {
            run.KeyCollected -= PlayKey;
            run.FragmentCollected -= PlayFragment;
            source.Stop();
        }

        private void PlayKey()
        {
            if (keyClip != null)
                source.PlayOneShot(keyClip, keyGain);
        }

        private void PlayFragment()
        {
            if (fragmentClip != null)
                source.PlayOneShot(fragmentClip, fragmentGain);
        }
    }
}
