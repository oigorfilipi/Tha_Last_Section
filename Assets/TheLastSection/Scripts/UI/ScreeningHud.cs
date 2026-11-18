using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class ScreeningHud : MonoBehaviour
    {
        [SerializeField] private ScreeningRun run;
        [SerializeField] private ScreeningCase caseData;
        [SerializeField] private ScreeningProjection projection;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private Text eraLabel;
        [SerializeField] private Text objectiveLabel;
        [SerializeField] private Text settingsLabel;
        [SerializeField] private Text cueLabel;
        [SerializeField] private Text interactionLabel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text heading;
        [SerializeField] private Text body;
        [SerializeField] private RawImage resultImage;
        [SerializeField] private Text resultCaption;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject resultButtons;

        private ScreeningDocument shownDocument;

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
            settingsLabel.text = $"Lente  {(int)projection.Lens} mm     Fotograma  {(int)projection.Frame}";
            cueLabel.text = run.HasCue ? "[J] Consultar ficha de projeção" : "Ficha de Helena na bancada do passado";
            interactionLabel.text = playerInteraction.Prompt;
            interactionLabel.enabled = run.Document == ScreeningDocument.None &&
                !string.IsNullOrEmpty(playerInteraction.Prompt);

            if (shownDocument != run.Document)
            {
                shownDocument = run.Document;
                ShowDocument(shownDocument);
            }
        }

        private string Objective()
        {
            if (run.InPast && run.HasImage)
                return "Volte ao presente e leia o registro do fotograma";
            if (run.InPast && run.IsRevealing)
                return "Volte ao presente para ver o fotograma";
            if (run.InPast)
                return run.HasCue ? "Volte ao presente e ajuste o projetor de fotogramas" : "Leia a ficha de Helena na bancada à direita";
            if (!run.HasCue)
                return "Troque para o passado e procure a ficha de projeção";

            return projection.Result switch
            {
                ScreeningResult.WrongFrame => "A tela mostra o corredor vazio. Confira o fotograma.",
                ScreeningResult.OutOfFocus => "O fotograma está desfocado. Confira a lente.",
                ScreeningResult.Revealing => "Aguarde a imagem aparecer na tela",
                ScreeningResult.Recovered => "Veja a imagem e leia o registro à direita da tela",
                _ => "Ajuste a lente e o fotograma. Use o botão central para projetar."
            };
        }

        private void ShowDocument(ScreeningDocument document)
        {
            overlay.SetActive(document != ScreeningDocument.None);
            if (document == ScreeningDocument.None)
                return;

            var isRecord = document == ScreeningDocument.Record;
            var isCue = document == ScreeningDocument.Cue;
            heading.text = isRecord ? caseData.RecordTitle : isCue ? caseData.CueTitle : caseData.OpeningTitle;
            body.enabled = !isRecord;
            body.text = isCue ? caseData.CueBody : caseData.OpeningBody;
            resultImage.enabled = isRecord;
            resultImage.texture = isRecord ? caseData.DeliveryImage : null;
            resultCaption.enabled = isRecord;
            resultCaption.text = isRecord ? caseData.RecordBody : string.Empty;
            closeButton.SetActive(!isRecord);
            resultButtons.SetActive(isRecord);
        }
    }
}
