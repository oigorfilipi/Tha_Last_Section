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

        internal void Show(AchievementDefinition achievement)
        {
            title.text = achievement.Title;
            icon.sprite = achievement.Icon;
            animator.enabled = true;
            animator.Play(RevealAnimation, 0, 0f);
            sound.Play();
        }
    }
}
