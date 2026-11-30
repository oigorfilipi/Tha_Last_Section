using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheLastSection
{
    [RequireComponent(typeof(Animator))]
    public sealed class EraTransition : MonoBehaviour
    {
        private static readonly int RevealState = Animator.StringToHash("Base Layer.Exibir");

        [SerializeField] private CinemaProjector projector;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private CanvasGroup card;
        [SerializeField] private TMP_Text title;
        [SerializeField] private Image leftAccent;
        [SerializeField] private Image rightAccent;
        [SerializeField] private Image background;
        [SerializeField] private Color pastColor;
        [SerializeField] private Color presentColor;
        [SerializeField] private Color pastBackground;
        [SerializeField] private Color presentBackground;
        [SerializeField] private AnimationClip revealClip;
        [SerializeField] private AnimationCurve opacity;

        private Animator animator;
        private float elapsed;
        private bool showing;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            card.alpha = 0f;
        }

        private void OnEnable()
        {
            projector.EraChanged += ShowEra;
        }

        private void OnDisable()
        {
            projector.EraChanged -= ShowEra;
            Hide();
        }

        private void ShowEra(CinemaEra era)
        {
            if (!playerInteraction.isActiveAndEnabled)
                return;

            var past = era == CinemaEra.Past;
            var accent = past ? pastColor : presentColor;
            title.text = past ? "PASSADO" : "PRESENTE";
            title.color = accent;
            leftAccent.color = accent;
            rightAccent.color = accent;
            background.color = past ? pastBackground : presentBackground;

            elapsed = 0f;
            card.alpha = opacity.Evaluate(0f);
            showing = true;
            animator.Play(RevealState, 0, 0f);
        }

        private void LateUpdate()
        {
            if (!showing || PauseMenu.IsPaused)
                return;

            elapsed += Time.deltaTime;
            if (elapsed >= revealClip.length || !playerInteraction.isActiveAndEnabled)
            {
                Hide();
                return;
            }

            card.alpha = opacity.Evaluate(elapsed / revealClip.length);
        }

        private void Hide()
        {
            showing = false;
            card.alpha = 0f;
        }
    }
}
