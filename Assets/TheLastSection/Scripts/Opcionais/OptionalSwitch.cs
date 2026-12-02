using UnityEngine;

namespace TheLastSection
{
    public sealed class OptionalSwitch : CinemaInteractable
    {
        private static readonly int On = Animator.StringToHash("Ligado");

        [SerializeField] private Animator lever;
        [SerializeField] private Light lamp;
        [SerializeField] private GameObject indicator;
        [SerializeField] private AudioSource click;
        [SerializeField] private bool startsOn;

        private bool isOn;

        public override string Prompt => isOn ? "[E] Apagar a luminária" : "[E] Acender a luminária";

        private void Awake() => Apply(startsOn);

        public override void Interact() => InteractWithGesture();

        internal override LiaGesture? InteractWithGesture()
        {
            Apply(!isOn);
            click.Play();
            return LiaGesture.Press;
        }

        private void Apply(bool value)
        {
            isOn = value;
            lamp.enabled = value;
            indicator.SetActive(value);
            lever.SetBool(On, value);
        }
    }
}
