using UnityEngine;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class CinemaHud : MonoBehaviour
    {
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private CinemaRun run;
        [SerializeField] private TechnicalDoor technicalDoor;
        [SerializeField] private FilmFragment boothFragment;
        [SerializeField] private CartPressurePlate pressurePlate;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private Text eraLabel;
        [SerializeField] private Text objectiveLabel;
        [SerializeField] private Text interactionLabel;
        [SerializeField] private Text scoreLabel;
        [SerializeField] private Text timerLabel;
        [SerializeField] private Text keyLabel;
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
            keyLabel.text = run.HasKey ? "Chave obtida" : "Chave pendente";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = playing && !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (!playing && !resultPanel.activeSelf)
            {
                resultLabel.text = run.Result == RunResult.Won ? "Você saiu do cinema" : "O tempo acabou";
                resultPanel.SetActive(true);
            }
        }

        private string Objective(bool inPast)
        {
            var readyForPresent = run.HasKey && boothFragment.IsCollected;
            if (inPast)
                return readyForPresent
                    ? "Volte ao projetor e troque para o presente"
                    : "Passe à direita da tela e recolha a chave e o filme";

            if (!readyForPresent)
                return "Troque o rolo para acessar a cabine no passado";

            if (!technicalDoor.IsOpen)
                return "Use a chave na porta dourada à direita da tela";

            if (!pressurePlate.IsOpen)
                return "Empurre o carrinho ciano até a placa dourada";

            return run.Fragments == run.RequiredFragments
                ? "Siga até a marca verde para sair"
                : "Atravesse a grade e recolha o filme restante";
        }
    }
}
