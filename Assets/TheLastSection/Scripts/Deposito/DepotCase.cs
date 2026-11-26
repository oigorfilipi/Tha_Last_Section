using System;
using UnityEngine;

namespace TheLastSection
{
    internal enum DepotGoal { FindPlan, ParkCrates, ClearBay, CheckCode, Transfer }

    [CreateAssetMenu(menuName = "The Last Section/Caso do depósito", fileName = "CasoDeposito")]
    public sealed class DepotCase : ScriptableObject
    {
        [Serializable]
        internal sealed class Step
        {
            [SerializeField] private DepotGoal goal;
            [SerializeField] private string objective;
            [SerializeField, TextArea(2, 4)] private string subtleHint;
            [SerializeField, TextArea(2, 4)] private string specificHint;
            [SerializeField, TextArea(2, 4)] private string directHint;

            internal DepotGoal Goal => goal;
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
        [SerializeField] private Step[] guidance = Array.Empty<Step>();

        public string OpeningTitle => openingTitle;
        public string OpeningBody => openingBody;
        public string DiagramTitle => diagramTitle;
        public string DiagramBody => diagramBody;
        public string RecordTitle => recordTitle;
        public string RecordBody => recordBody;

        internal Step GuidanceFor(DepotGoal goal)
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
