using UnityEngine;

namespace TheLastSection
{
    public enum CinemaEra
    {
        Present,
        Past
    }

    public sealed class CinemaProjector : MonoBehaviour
    {
        [SerializeField] private GameObject presentSet;
        [SerializeField] private GameObject pastSet;
        [SerializeField] private CinemaEra initialEra = CinemaEra.Present;

        public CinemaEra CurrentEra { get; private set; }

        private void Awake()
        {
            SetEra(initialEra);
        }

        public void SwitchEra()
        {
            SetEra(CurrentEra == CinemaEra.Present ? CinemaEra.Past : CinemaEra.Present);
        }

        private void SetEra(CinemaEra era)
        {
            CurrentEra = era;
            presentSet.SetActive(era == CinemaEra.Present);
            pastSet.SetActive(era == CinemaEra.Past);
        }
    }
}
