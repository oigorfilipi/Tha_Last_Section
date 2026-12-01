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

        private void OnEnable() => AchievementCatalog.Unlocked += Show;

        private void OnDisable()
        {
            AchievementCatalog.Unlocked -= Show;
            pending.Clear();
            playing = false;
        }

        private void Update()
        {
            if (!playing || PauseMenu.IsPaused || animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
                return;

            if (pending.Count > 0)
                Play(pending.Dequeue());
            else
                playing = false;
        }

        internal void Show(AchievementDefinition achievement)
        {
            if (playing)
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
