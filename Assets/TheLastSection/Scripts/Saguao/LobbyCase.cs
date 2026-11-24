using UnityEngine;

namespace TheLastSection
{
    [CreateAssetMenu(menuName = "The Last Section/Caso do saguão", fileName = "CasoSaguao")]
    public sealed class LobbyCase : ScriptableObject
    {
        [SerializeField] private string openingTitle;
        [SerializeField, TextArea(3, 8)] private string openingBody;
        [SerializeField] private string reportTitle;
        [SerializeField, TextArea(3, 8)] private string reportBody;
        [SerializeField] private string witnessTitle;
        [SerializeField, TextArea(3, 8)] private string witnessBody;
        [SerializeField] private string photoTitle;
        [SerializeField] private string photoCaption;
        [SerializeField] private string comparisonTitle;
        [SerializeField] private string recordTitle;
        [SerializeField, TextArea(3, 8)] private string recordBody;
        [SerializeField] private string receiptTitle;
        [SerializeField, TextArea(3, 8)] private string receiptBody;
        [SerializeField] private ScreeningCase screeningCase;

        public string OpeningTitle => openingTitle;
        public string OpeningBody => openingBody;
        public string ReportTitle => reportTitle;
        public string ReportBody => reportBody;
        public string WitnessTitle => witnessTitle;
        public string WitnessBody => witnessBody;
        public string PhotoTitle => photoTitle;
        public string PhotoCaption => photoCaption;
        public string ComparisonTitle => comparisonTitle;
        public string RecordTitle => recordTitle;
        public string RecordBody => recordBody;
        public string ReceiptTitle => receiptTitle;
        public string ReceiptBody => receiptBody;
        public Texture2D WitnessPhoto => screeningCase.DeliveryImage;
    }
}
