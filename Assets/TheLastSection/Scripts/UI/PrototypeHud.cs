using UnityEngine;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class PrototypeHud : MonoBehaviour
    {
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private BoothCheckpoint checkpoint;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private Text eraLabel;
        [SerializeField] private Text objectiveLabel;
        [SerializeField] private Text interactionLabel;

        private void LateUpdate()
        {
            var inPast = projector.CurrentEra == CinemaEra.Past;
            eraLabel.text = inPast ? "PASSADO" : "PRESENTE";
            objectiveLabel.text = checkpoint.Reached
                ? "Cabine alcançada"
                : inPast
                    ? "Siga pela passagem à direita da tela"
                    : "Troque o rolo para liberar a cabine";
            interactionLabel.enabled = playerInteraction.CanInteract;
        }
    }
}
