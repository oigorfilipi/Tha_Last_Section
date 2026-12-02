using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class SecretPickup : CinemaInteractable
    {
        [SerializeField] private SecretDefinition relic;
        [SerializeField] private bool needsFlashlight;
        [SerializeField] private GameObject model;

        private BoxCollider target;
        private PlayerFlashlight flashlight;

        public override string Prompt => CanFind ? "[E] Recolher " + relic.Title : null;

        private bool CanFind => !needsFlashlight || flashlight != null && flashlight.Illuminates(target);

        private void Awake()
        {
            target = GetComponent<BoxCollider>();
            if (needsFlashlight)
                flashlight = FindAnyObjectByType<PlayerFlashlight>();
        }

        private void OnEnable()
        {
            if (relic.IsDiscovered)
                gameObject.SetActive(false);
            else if (needsFlashlight)
                model.SetActive(false);
        }

        private void LateUpdate()
        {
            if (needsFlashlight)
                model.SetActive(CanFind);
        }

        public override void Interact() => InteractWithGesture();

        internal override LiaGesture? InteractWithGesture()
        {
            if (!isActiveAndEnabled || !CanFind || !relic.Discover())
                return null;

            gameObject.SetActive(false);
            return LiaGesture.Collect;
        }
    }
}
