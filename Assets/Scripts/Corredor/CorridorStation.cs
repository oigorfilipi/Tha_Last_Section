using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class CorridorStation : CinemaInteractable
    {
        [SerializeField] private CorridorRun run;
        [SerializeField] private CorridorStationAction action;

        public override string Prompt => action switch
        {
            CorridorStationAction.Flashlight => "[E] Pegar lanterna",
            CorridorStationAction.RouteNote => "[E] Ler ficha de ronda",
            _ => "[E] Ler registro da saída lateral"
        };

        private void Start()
        {
            if (action == CorridorStationAction.Flashlight && run.HasFlashlight)
                gameObject.SetActive(false);
        }

        public override void Interact()
        {
            switch (action)
            {
                case CorridorStationAction.Record:
                    run.ReadRecord();
                    break;
                case CorridorStationAction.RouteNote:
                    run.ReadRouteNote();
                    break;
                case CorridorStationAction.Flashlight when run.CollectFlashlight():
                    gameObject.SetActive(false);
                    break;
            }
        }
    }
}
