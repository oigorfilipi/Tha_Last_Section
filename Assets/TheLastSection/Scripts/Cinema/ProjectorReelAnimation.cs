using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CinemaProjector), typeof(Animator))]
    public sealed class ProjectorReelAnimation : MonoBehaviour
    {
        private static readonly int SpinTrigger = Animator.StringToHash("GirarRolos");

        private CinemaProjector projector;
        private Animator animator;

        private void Awake()
        {
            projector = GetComponent<CinemaProjector>();
            animator = GetComponent<Animator>();
        }

        private void OnEnable()
        {
            projector.EraChanged += Spin;
        }

        private void OnDisable()
        {
            projector.EraChanged -= Spin;
        }

        private void Spin(CinemaEra era)
        {
            animator.SetTrigger(SpinTrigger);
        }
    }
}
