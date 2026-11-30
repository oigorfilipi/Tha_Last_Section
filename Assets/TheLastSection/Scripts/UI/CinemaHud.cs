using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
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
        [SerializeField] private CabinGuidance guidance;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private BoxCollider doorLeaf;
        [SerializeField] private BoxCollider gateLeaf;
        [SerializeField, Min(0f)] private float standingClearance = 1.82f;
        [SerializeField] private TMP_Text eraLabel;
        [SerializeField] private TMP_Text objectiveLabel;
        [SerializeField] private TMP_Text clueLabel;
        [SerializeField] private TMP_Text projectionLabel;
        [SerializeField] private TMP_Text interactionLabel;
        [SerializeField] private TMP_Text scoreLabel;
        [SerializeField] private TMP_Text timerLabel;
        [SerializeField] private TMP_Text keyLabel;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private GameObject nextPhaseButton;
        [SerializeField] private Button retryButton;
        [SerializeField] private TMP_Text resultLabel;
        [SerializeField] private TMP_Text resultDetails;
        [SerializeField] private CinemaMemory memory;

        internal CabinGuidance.Step CurrentGuidance => OpeningStatus == null && guidance != null
            ? guidance.For(CurrentGoal()) : null;

        private string OpeningStatus
        {
            get
            {
                if (projector.CurrentEra != CinemaEra.Present)
                    return null;
                if (technicalDoor.IsOpen && BelowStandingClearance(doorLeaf))
                    return "Porta técnica abrindo";
                if (pressurePlate.IsOpen && BelowStandingClearance(gateLeaf))
                    return "Grade do corredor subindo";
                return null;
            }
        }

        private bool BelowStandingClearance(BoxCollider leaf) => leaf != null &&
            leaf.bounds.min.y - leaf.transform.parent.position.y < standingClearance;

        private void LateUpdate()
        {
            var inPast = projector.CurrentEra == CinemaEra.Past;
            var playing = run.Result == RunResult.Playing;
            var seconds = Mathf.CeilToInt(run.RemainingSeconds);
            var step = CurrentGuidance;

            eraLabel.text = inPast ? "PASSADO" : "PRESENTE";
            objectiveLabel.text = step?.Objective ?? OpeningStatus ?? "Investigue o que aconteceu na cabine";
            var clueStatus = run.DiscoveredClue != null ? "[J] Consultar programa" : "Pista pendente";
            if (run.HasReadIncident)
                clueStatus += " · Ficha lida";
            if (playing && !run.IsReading && !PauseMenu.IsPaused && step?.HasHints == true)
                clueStatus += " · [H] Dicas";
            clueLabel.text = clueStatus;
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
                var advance = nextPhaseButton.GetComponent<Button>();
                var target = won && advance.IsInteractable() ? advance : retryButton;
                EventSystem.current?.SetSelectedGameObject(target.gameObject);
            }
        }

        private string ProjectionStatus()
        {
            if (!run.HasStartedCountdown)
                return "Cronômetro aguardando";

            if (run.HasRestoredProjection)
                return projectionPanel.IsCompartmentOpen
                    ? "Projeção ajustada. Compartimento aberto."
                    : "Projeção ajustada. Compartimento abrindo.";

            if (projectionPanel.LastInputWasWrong)
                return "Ordem incorreta. Sequência reiniciada em 0/3.";

            return $"Sequência  {projectionPanel.AcceptedSymbols}/{ProjectionPanel.SequenceLength}";
        }

        private CabinGoal CurrentGoal()
        {
            var hasClue = run.DiscoveredClue != null;
            var hasBoothItems = run.HasKey && boothFragment.IsCollected;
            if (projector.CurrentEra == CinemaEra.Past)
            {
                if (!hasClue)
                    return CabinGoal.ReadProgramme;
                return hasBoothItems ? CabinGoal.ReturnToPresent : CabinGoal.SearchBooth;
            }

            if (!hasClue || !hasBoothItems)
                return CabinGoal.FindBooth;

            if (!technicalDoor.IsOpen)
                return CabinGoal.EnterTechnicalArea;

            if (!pressurePlate.IsOpen)
                return CabinGoal.OpenPassage;

            if (!run.HasRestoredProjection)
                return CabinGoal.RestoreProjection;

            if (!projectionPanel.IsCompartmentOpen)
                return CabinGoal.WaitForCompartment;

            return run.Fragments == run.RequiredFragments
                ? CabinGoal.Exit
                : CabinGoal.FindFragment;
        }
    }
}
