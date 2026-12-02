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

        private CharacterController player;
        private float blockedUntil;

        public event Action<CinemaEra> EraChanged;

        public CinemaEra CurrentEra { get; private set; }
        public override string Prompt => Time.unscaledTime < blockedUntil
            ? "Sem espaço na outra época. Afaste-se e tente novamente."
            : "[E] Trocar rolo";

        public override void Interact() => SwitchEra();

        internal override LiaGesture? InteractWithGesture() =>
            TrySwitchEra() ? LiaGesture.Reach : null;

        private void Awake()
        {
            SetEra(initialEra);
        }

        public void SwitchEra() => TrySwitchEra();

        private bool TrySwitchEra()
        {
            var next = CurrentEra == CinemaEra.Present ? CinemaEra.Past : CinemaEra.Present;
            var destination = next == CinemaEra.Past ? pastSet : presentSet;
            if (player == null)
                player = FindAnyObjectByType<FirstPersonController>()?.GetComponent<CharacterController>();

            if (player == null || !EraCollisionCheck.HasSpace(player, destination))
            {
                blockedUntil = Time.unscaledTime + 2f;
                return false;
            }

            blockedUntil = 0f;
            SetEra(next);
            switchSound.Play();
            PuzzleAchievementAttempt.ChangedEra();
            EraChanged?.Invoke(CurrentEra);
            return true;
        }

        private void SetEra(CinemaEra era)
        {
            CurrentEra = era;
            presentSet.SetActive(era == CinemaEra.Present);
            pastSet.SetActive(era == CinemaEra.Past);
        }
    }
}
