using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class FinaleHud : MonoBehaviour
    {
        [SerializeField] private FinaleRun run;
        [SerializeField] private FinaleCase caseData;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private GameObject gameplayHud;
        [SerializeField] private Text eraLabel;
        [SerializeField] private Text objectiveLabel;
        [SerializeField] private Text reelsLabel;
        [SerializeField] private Text alignmentLabel;
        [SerializeField] private Text interactionLabel;
        [SerializeField] private GameObject subtitles;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text heading;
        [SerializeField] private Text body;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;
        [SerializeField] private Button endCampaignButton;

        private FinaleView shownView;

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (keyboard.enterKey.wasPressedThisFrame)
                run.CloseDocument();
            if (keyboard.jKey.wasPressedThisFrame)
                run.ConsultCue();
        }

        private void LateUpdate()
        {
            eraLabel.text = run.InPast ? "PASSADO" : "PRESENTE";
            objectiveLabel.text = Objective();
            reelsLabel.text = $"Rolos montados  {(run.HasMountedA ? 1 : 0) + (run.HasMountedB ? 1 : 0)}/2";
            alignmentLabel.text = run.IsAligned ? "Projeção alinhada · [J] Anotação de Helena" : "Projeção desalinhada · [J] Anotação de Helena";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.View == FinaleView.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownView != run.View)
            {
                shownView = run.View;
                ShowView(shownView);
            }

            if (shownView == FinaleView.Ending && !PauseMenu.BlocksGameplayInput)
                RestoreEndingFocus();
        }

        private void RestoreEndingFocus()
        {
            var events = EventSystem.current;
            if (events == null)
                return;

            var selected = events.currentSelectedGameObject;
            if (selected == null || !selected.activeInHierarchy || !selected.transform.IsChildOf(resultButtons.transform))
                events.SetSelectedGameObject(endCampaignButton.gameObject);
        }

        private string Objective()
        {
            if (run.InPast)
            {
                if (!run.HasReelA)
                    return "Pegue o rolo A na bancada à direita";
                return run.IsAligned ? "Volte ao presente com o rolo A" : "Alinhe a projeção no painel à esquerda";
            }

            if (!run.HasReelA || !run.IsAligned)
                return "Troque para o passado e prepare a projeção";
            if (!run.HasMountedA)
                return "Instale o rolo A no encaixe esquerdo";
            if (!run.HasMountedB)
                return run.HasReelB ? "Instale o rolo B no encaixe direito" : "Recupere o rolo B no Arquivo Fechado";
            return "Acione o botão central para exibir os depoimentos";
        }

        private void ShowView(FinaleView view)
        {
            var inFilm = view == FinaleView.Screening;
            var finished = view == FinaleView.Ending;
            gameplayHud.SetActive(!inFilm && !finished);
            subtitles.SetActive(inFilm);
            var reading = view != FinaleView.None && !inFilm;
            overlay.SetActive(reading);
            if (!reading)
                return;

            (heading.text, body.text) = view switch
            {
                FinaleView.Cue => (caseData.CueTitle, caseData.CueBody),
                FinaleView.Ending => (caseData.EndingTitle, caseData.EndingBody),
                _ => (caseData.OpeningTitle, caseData.OpeningBody)
            };
            closeButton.SetActive(!finished);
            resultButtons.SetActive(finished);
        }
    }
}
