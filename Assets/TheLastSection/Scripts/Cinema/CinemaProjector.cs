using System;
using UnityEngine;

namespace TheLastSection
{
    public enum CinemaEra
    {
        Present,
        Past
    }

    public sealed class CinemaProjector : CinemaInteractable
    {
        [SerializeField] private GameObject presentSet;
        [SerializeField] private GameObject pastSet;
        [SerializeField] private CinemaEra initialEra = CinemaEra.Present;
        [SerializeField] private AudioSource switchSound;

        public event Action<CinemaEra> EraChanged;

        public CinemaEra CurrentEra { get; private set; }
        public override string Prompt => "[E] Trocar rolo";

        public override void Interact()
        {
            SwitchEra();
        }

        private void Awake()
        {
            SetEra(initialEra);
        }

        public void SwitchEra()
        {
            SetEra(CurrentEra == CinemaEra.Present ? CinemaEra.Past : CinemaEra.Present);
            switchSound.Play();
            EraChanged?.Invoke(CurrentEra);
        }

        private void SetEra(CinemaEra era)
        {
            CurrentEra = era;
            presentSet.SetActive(era == CinemaEra.Present);
            pastSet.SetActive(era == CinemaEra.Past);
        }
    }
}
