using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ProjectionPanel), typeof(AudioSource))]
    public sealed class ProjectionPanelAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip acceptedClip;
        [SerializeField] private AudioClip rejectedClip;

        private ProjectionPanel panel;
        private AudioSource source;

        private void Awake()
        {
            panel = GetComponent<ProjectionPanel>();
            source = GetComponent<AudioSource>();
        }

        private void OnEnable()
        {
            panel.ProjectionRestored += PlayAccepted;
            panel.SequenceRejected += PlayRejected;
        }

        private void OnDisable()
        {
            panel.ProjectionRestored -= PlayAccepted;
            panel.SequenceRejected -= PlayRejected;
            source.Stop();
        }

        private void PlayAccepted() => Play(acceptedClip);
        private void PlayRejected() => Play(rejectedClip);

        private void Play(AudioClip clip)
        {
            if (clip == null)
                return;

            source.Stop();
            source.clip = clip;
            source.Play();
        }
    }
}
