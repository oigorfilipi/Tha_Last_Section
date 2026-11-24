using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class CorridorStation : CinemaInteractable
    {
        [SerializeField] private CorridorRun run;
        [SerializeField] private CorridorStationAction action;

        public override string Prompt => action == CorridorStationAction.Flashlight
            ? "[E] Pegar lanterna"
            : "[E] Ler registro da saída lateral";

        private void Start()
        {
            if (action == CorridorStationAction.Flashlight && run.HasFlashlight)
                gameObject.SetActive(false);
        }

        public override void Interact()
        {
            if (action == CorridorStationAction.Record)
                run.ReadRecord();
            else if (run.CollectFlashlight())
                gameObject.SetActive(false);
        }
    }
}
