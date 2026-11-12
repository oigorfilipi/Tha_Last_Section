using UnityEngine;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class CinemaHud : MonoBehaviour
    {
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private CinemaRun run;
        [SerializeField] private CartPressurePlate pressurePlate;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private Text eraLabel;
        [SerializeField] private Text objectiveLabel;
        [SerializeField] private Text interactionLabel;
        [SerializeField] private Text scoreLabel;
        [SerializeField] private Text timerLabel;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private Text resultLabel;

        private void LateUpdate()
        {
            var inPast = projector.CurrentEra == CinemaEra.Past;
            var playing = run.Result == RunResult.Playing;
            var seconds = Mathf.CeilToInt(run.RemainingSeconds);

            eraLabel.text = inPast ? "PASSADO" : "PRESENTE";
            objectiveLabel.text = Objective(inPast);
            scoreLabel.text = $"Filme  {run.Fragments}/{run.RequiredFragments}";
            timerLabel.text = $"{seconds / 60:00}:{seconds % 60:00}";
            interactionLabel.enabled = playing && playerInteraction.CanInteract;

            if (!playing && !resultPanel.activeSelf)
            {
                resultLabel.text = run.Result == RunResult.Won ? "Você saiu do cinema" : "O tempo acabou";
                resultPanel.SetActive(true);
            }
        }

        private string Objective(bool inPast)
        {
            if (!inPast)
                return "Troque o rolo para liberar a cabine";

            if (run.Fragments == run.RequiredFragments)
                return "Siga até a marca verde para sair";

            if (!pressurePlate.IsOpen)
                return run.Fragments == 0
                    ? "Entre na cabine e recolha um fragmento dourado"
                    : "Empurre o carrinho ciano até a placa dourada";

            return "Recolha o fragmento de filme restante";
        }
    }
}
