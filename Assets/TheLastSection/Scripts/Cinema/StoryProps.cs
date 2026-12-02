using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    public sealed class StoryProps : MonoBehaviour
    {
        [SerializeField] private GameObject present;
        [SerializeField] private GameObject past;

        private CinemaProjector projector;

        private void OnEnable()
        {
            projector = FindAnyObjectByType<CinemaProjector>();
            if (projector == null) return;
            projector.EraChanged += ShowEra;
            if (didStart) ShowEra(projector.CurrentEra);
        }

        private void Start()
        {
            if (projector != null)
                ShowEra(projector.CurrentEra);
        }

        private void OnDisable()
        {
            if (projector != null)
                projector.EraChanged -= ShowEra;
        }

        private void ShowEra(CinemaEra era)
        {
            present.SetActive(era == CinemaEra.Present);
            past.SetActive(era == CinemaEra.Past);
        }
    }
}
