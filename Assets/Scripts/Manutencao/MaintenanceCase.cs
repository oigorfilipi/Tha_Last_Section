using System;
using UnityEngine;

namespace TheLastSection
{
    internal enum MaintenanceGoal
    {
        InspectWorkshop,
        FindModule,
        FindDiagram,
        InstallModule,
        TraceCircuit,
        WaitForRecord,
        ReadRecord
    }

    [CreateAssetMenu(menuName = "The Last Section/Caso da manutenção", fileName = "CasoManutencao")]
    public sealed class MaintenanceCase : ScriptableObject
    {
        [Serializable]
        internal sealed class Step
        {
            [SerializeField] private MaintenanceGoal goal;
            [SerializeField] private string objective;
            [SerializeField, TextArea(2, 4)] private string subtleHint;
            [SerializeField, TextArea(2, 4)] private string specificHint;
            [SerializeField, TextArea(2, 4)] private string directHint;

            internal MaintenanceGoal Goal => goal;
            internal string Objective => objective;
            internal bool HasHints => !string.IsNullOrWhiteSpace(subtleHint);

            internal string HintAt(int level) => level switch
            {
                1 => subtleHint,
                2 => specificHint,
                _ => directHint
            };
        }

        [SerializeField] private string openingTitle;
        [SerializeField, TextArea(3, 8)] private string openingBody;
        [SerializeField] private string diagramTitle;
        [SerializeField, TextArea(3, 8)] private string diagramBody;
        [SerializeField] private string recordTitle;
        [SerializeField, TextArea(3, 8)] private string recordBody;
        [SerializeField] private CircuitSource requiredSource = CircuitSource.Cabine;
        [SerializeField] private CircuitDestination requiredDestination = CircuitDestination.Corredor;
        [SerializeField] private Step[] guidance = Array.Empty<Step>();

        public string OpeningTitle => openingTitle;
        public string OpeningBody => openingBody;
        public string DiagramTitle => diagramTitle;
        public string DiagramBody => diagramBody;
        public string RecordTitle => recordTitle;
        public string RecordBody => recordBody;
        public CircuitSource RequiredSource => requiredSource;
        public CircuitDestination RequiredDestination => requiredDestination;

        internal Step GuidanceFor(MaintenanceGoal goal)
        {
            foreach (var step in guidance)
            {
                if (step.Goal == goal)
                    return step;
            }

            return null;
        }
    }
}
