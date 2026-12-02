using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class CorridorMark : CinemaInteractable
    {
        [SerializeField] private CorridorRun run;
        [SerializeField] private PlayerFlashlight flashlight;
        [SerializeField] private GameObject revealedPaint;
        [SerializeField] private GameObject confirmedPaint;
        [SerializeField] private Light inspectionLamp;

        private BoxCollider target;

        public bool IsLit => flashlight.Illuminates(target);

        public override string Prompt
        {
            get
            {
                if (run.IsConfirmed(this))
                    return "Marca registrada";
                if (!IsLit)
                    return null;

                return run.RejectedMark == this
                    ? "Fora de ordem. Confira a ficha de ronda."
                    : "[E] Registrar marca de Inês";
            }
        }

        private void Awake()
        {
            target = GetComponent<BoxCollider>();
        }

        private void LateUpdate()
        {
            var confirmed = run.IsConfirmed(this);
            revealedPaint.SetActive(!confirmed && IsLit);
            confirmedPaint.SetActive(confirmed);
            if (inspectionLamp != null)
                inspectionLamp.enabled = confirmed;
        }

        public override void Interact() => run.ConfirmMark(this);

        internal override LiaGesture? InteractWithGesture() =>
            run.TryConfirmMark(this) ? LiaGesture.Press : null;
    }
}
