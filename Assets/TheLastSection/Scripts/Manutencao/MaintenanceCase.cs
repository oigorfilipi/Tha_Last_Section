using UnityEngine;

namespace TheLastSection
{
    [CreateAssetMenu(menuName = "The Last Section/Caso da manutenção", fileName = "CasoManutencao")]
    public sealed class MaintenanceCase : ScriptableObject
    {
        [SerializeField] private string openingTitle;
        [SerializeField, TextArea(3, 8)] private string openingBody;
        [SerializeField] private string diagramTitle;
        [SerializeField, TextArea(3, 8)] private string diagramBody;
        [SerializeField] private string recordTitle;
        [SerializeField, TextArea(3, 8)] private string recordBody;
        [SerializeField] private CircuitSource requiredSource = CircuitSource.Cabine;
        [SerializeField] private CircuitDestination requiredDestination = CircuitDestination.Corredor;

        public string OpeningTitle => openingTitle;
        public string OpeningBody => openingBody;
        public string DiagramTitle => diagramTitle;
        public string DiagramBody => diagramBody;
        public string RecordTitle => recordTitle;
        public string RecordBody => recordBody;
        public CircuitSource RequiredSource => requiredSource;
        public CircuitDestination RequiredDestination => requiredDestination;
    }
}
