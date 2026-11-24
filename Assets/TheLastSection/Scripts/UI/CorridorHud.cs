using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class CorridorHud : MonoBehaviour
    {
        [SerializeField] private CorridorRun run;
        [SerializeField] private CorridorCase caseData;
        [SerializeField] private CinemaProjector projector;
        [SerializeField] private PlayerFlashlight flashlight;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private Text eraLabel;
        [SerializeField] private Text objectiveLabel;
        [SerializeField] private Text marksLabel;
        [SerializeField] private Text flashlightLabel;
        [SerializeField] private Text interactionLabel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text heading;
        [SerializeField] private Text body;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;

        private CorridorDocument shownDocument;

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (keyboard.enterKey.wasPressedThisFrame)
                run.CloseOpening();
        }

        private void LateUpdate()
        {
            var inPast = projector.CurrentEra == CinemaEra.Past;
            eraLabel.text = inPast ? "PASSADO" : "PRESENTE";
            objectiveLabel.text = Objective(inPast);
            marksLabel.text = $"Marcas registradas  {run.MarksRead}/{run.MarkCount}";
            flashlightLabel.text = flashlight.IsHeld
                ? (flashlight.IsOn ? "[F] Desligar lanterna" : "[F] Ligar lanterna")
                : run.HasFlashlight ? "[1] Equipar lanterna" : "Lanterna no posto de vigia do passado";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.Document == CorridorDocument.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownDocument != run.Document)
            {
                shownDocument = run.Document;
                ShowDocument(shownDocument);
            }
        }

        private void ShowDocument(CorridorDocument document)
        {
            overlay.SetActive(document != CorridorDocument.None);
            if (document == CorridorDocument.None)
                return;

            var result = document == CorridorDocument.Record;
            heading.text = result ? caseData.RecordTitle : caseData.OpeningTitle;
            body.text = result ? caseData.RecordBody :
                (run.HasFlashlight ? caseData.OpeningBodyWithFlashlight : caseData.OpeningBody);
            closeButton.SetActive(!result);
            resultButtons.SetActive(result);
        }

        private string Objective(bool inPast)
        {
            if (!run.HasFlashlight)
                return inPast ? "Pegue a lanterna na bancada do posto de vigia" : "Troque para o passado e procure a lanterna";
            if (inPast)
                return "Volte ao presente com a lanterna";
            if (run.IsRouteOpen)
                return "Atravesse a grade e leia o registro da saída lateral";
            if (!flashlight.IsHeld)
                return "Equipe a lanterna com 1 e ilumine o rodapé";
            return flashlight.IsOn
                ? $"{run.NextMarkHint} · Mire e use [E]"
                : "Ligue a lanterna com F e ilumine o rodapé";
        }
    }
}
