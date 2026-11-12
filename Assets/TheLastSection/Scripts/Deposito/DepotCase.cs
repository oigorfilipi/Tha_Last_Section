using UnityEngine;

namespace TheLastSection
{
    [CreateAssetMenu(menuName = "The Last Section/Caso do depósito", fileName = "CasoDeposito")]
    public sealed class DepotCase : ScriptableObject
    {
        [SerializeField] private string openingTitle;
        [SerializeField, TextArea(3, 8)] private string openingBody;
        [SerializeField] private string diagramTitle;
        [SerializeField, TextArea(3, 8)] private string diagramBody;
        [SerializeField] private string recordTitle;
        [SerializeField, TextArea(3, 8)] private string recordBody;

        public string OpeningTitle => openingTitle;
        public string OpeningBody => openingBody;
        public string DiagramTitle => diagramTitle;
        public string DiagramBody => diagramBody;
        public string RecordTitle => recordTitle;
        public string RecordBody => recordBody;
    }
}
