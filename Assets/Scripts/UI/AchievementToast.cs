using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class AchievementToast : MonoBehaviour
    {
        private static readonly int RevealAnimation = Animator.StringToHash("Base Layer.Exibir");

        [SerializeField] private Animator animator;
        [SerializeField] private TMP_Text title;
        [SerializeField] private Image icon;
        [SerializeField] private AudioSource sound;

        private readonly Queue<AchievementDefinition> pending = new();
        private bool playing;
        private static bool Defer => PauseMenu.BlocksGameplayInput || CabinOpening.PresentationActive;

        private void OnEnable() => AchievementCatalog.Unlocked += Show;

        private void OnDisable()
        {
            AchievementCatalog.Unlocked -= Show;
            pending.Clear();
            playing = false;
        }

        private void Update()
        {
            if (PauseMenu.IsPaused || playing && animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
                return;

            playing = false;
            if (pending.Count > 0 && !Defer)
                Play(pending.Dequeue());
        }

        internal void Show(AchievementDefinition achievement)
        {
            if (playing || pending.Count > 0 || Defer)
                pending.Enqueue(achievement);
            else
                Play(achievement);
        }

        private void Play(AchievementDefinition achievement)
        {
            playing = true;
            title.text = achievement.Title;
            icon.sprite = achievement.Icon;
            animator.enabled = true;
            animator.Play(RevealAnimation, 0, 0f);
            animator.Update(0f);
            sound.Play();
        }
    }
}
