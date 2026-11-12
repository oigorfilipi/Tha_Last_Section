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
        [SerializeField] private string searchHint;

        private BoxCollider target;

        public bool IsLit => flashlight.Illuminates(target);
        public string SearchHint => searchHint;

        public override string Prompt
        {
            get
            {
                if (run.IsConfirmed(this))
                    return "Marca registrada";
                if (!IsLit)
                    return null;

                return run.IsNext(this) ? "[E] Registrar marca de Inês" : "Siga a ordem indicada no objetivo";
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
        }

        public override void Interact()
        {
            run.ConfirmMark(this);
        }
    }
}
