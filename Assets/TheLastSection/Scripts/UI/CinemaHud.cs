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
        [SerializeField] private ProjectionPanel projectionPanel;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private Text eraLabel;
        [SerializeField] private Text objectiveLabel;
        [SerializeField] private Text clueLabel;
        [SerializeField] private Text projectionLabel;
        [SerializeField] private Text interactionLabel;
        [SerializeField] private Text scoreLabel;
        [SerializeField] private Text timerLabel;
        [SerializeField] private Text keyLabel;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private GameObject nextPhaseButton;
        [SerializeField] private Text resultLabel;
        [SerializeField] private Text resultDetails;
        [SerializeField] private CinemaMemory memory;

        private void LateUpdate()
        {
            var inPast = projector.CurrentEra == CinemaEra.Past;
            var playing = run.Result == RunResult.Playing;
            var seconds = Mathf.CeilToInt(run.RemainingSeconds);

            eraLabel.text = inPast ? "PASSADO" : "PRESENTE";
            objectiveLabel.text = Objective(inPast);
            var clueStatus = run.DiscoveredClue != null ? "[J] Consultar programa" : "Pista pendente";
            clueLabel.text = run.HasReadIncident ? clueStatus + " · Ficha lida" : clueStatus;
            projectionLabel.text = ProjectionStatus();
            scoreLabel.text = $"Filme  {run.Fragments}/{run.RequiredFragments}";
            timerLabel.text = $"{seconds / 60:00}:{seconds % 60:00}";
            keyLabel.text = run.HasKey ? "Chave obtida" : "Chave pendente";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = playing && !run.IsReading && !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (!playing && !resultPanel.activeSelf)
            {
                var won = run.Result == RunResult.Won;
                resultLabel.text = won ? "Trecho recuperado" : "O tempo acabou";
                resultDetails.text = won
                    ? memory.Title + "\n\n" + memory.Body +
                        (PhaseOneProgress.HasIncident ? "\n\nFicha de ocorrência arquivada." : "")
                    : $"Fragmentos recuperados  {run.Fragments}/{run.RequiredFragments}";
                nextPhaseButton.SetActive(won);
                resultPanel.SetActive(true);
            }
        }

        private string ProjectionStatus()
        {
            if (!run.HasStartedCountdown)
                return "Tempo começa quando o carrinho chega à placa";

            if (run.HasRestoredProjection)
                return projectionPanel.IsCompartmentOpen
                    ? "Projeção ajustada. Compartimento aberto."
                    : "Projeção ajustada. Compartimento abrindo.";

            if (projectionPanel.LastInputWasWrong)
                return "Ordem incorreta. Sequência reiniciada em 0/3.";

            return $"Sequência  {projectionPanel.AcceptedSymbols}/{ProjectionPanel.SequenceLength}";
        }

        private string Objective(bool inPast)
        {
            var hasClue = run.DiscoveredClue != null;
            var hasBoothItems = run.HasKey && boothFragment.IsCollected;
            if (inPast)
            {
                if (!hasClue)
                    return "Examine o programa no suporte da cabine";

                if (hasBoothItems)
                    return "Volte ao projetor e troque para o presente";

                if (run.HasKey)
                    return "Encoste no fragmento da cabine";

                return boothFragment.IsCollected
                    ? "Encoste na chave da cabine"
                    : "Encoste na chave e no fragmento da cabine";
            }

            if (!hasClue || !hasBoothItems)
                return "Troque o rolo para acessar a cabine no passado";

            if (!technicalDoor.IsOpen)
                return "Use a chave na porta dourada à direita da tela";

            if (!pressurePlate.IsOpen)
                return "Empurre o carrinho ciano até a placa dourada";

            if (!run.HasRestoredProjection)
                return "Use o programa no painel de símbolos após a grade";

            if (!projectionPanel.IsCompartmentOpen)
                return "Aguarde a abertura do compartimento";

            return run.Fragments == run.RequiredFragments
                ? "Siga até a marca verde para sair"
                : "Encoste no fragmento no compartimento aberto";
        }
    }
}
