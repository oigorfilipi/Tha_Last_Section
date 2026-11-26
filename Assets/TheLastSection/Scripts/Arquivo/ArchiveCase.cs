using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace TheLastSection
{
    public enum ReelMarker { Triangle, Circle, Bar }
    internal enum ArchivePosition { Position1, Position2, Position3 }
    internal enum ArchiveGoal { FindChart, Arrange, CheckReader, Retry, WaitForHatch, CollectReel }

    [CreateAssetMenu(menuName = "The Last Section/Caso do arquivo", fileName = "CasoArquivo")]
    public sealed class ArchiveCase : ScriptableObject
    {
        [Serializable]
        internal sealed class Step
        {
            [SerializeField] private ArchiveGoal goal;
            [SerializeField] private string objective;
            [SerializeField, TextArea(2, 4)] private string subtleHint;
            [SerializeField, TextArea(2, 4)] private string specificHint;
            [SerializeField, TextArea(2, 4)] private string directHint;

            internal ArchiveGoal Goal => goal;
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
        [SerializeField] private string chartTitle;
        [SerializeField, TextArea(3, 8)] private string chartBody;
        [SerializeField] private string recordTitle;
        [SerializeField, TextArea(3, 8)] private string recordBody;
        [SerializeField] private ArchivePosition firstPosition = ArchivePosition.Position2;
        [SerializeField] private ArchivePosition secondPosition = ArchivePosition.Position3;
        [SerializeField] private ArchivePosition thirdPosition = ArchivePosition.Position1;
        [SerializeField, FormerlySerializedAs("requiredMiddle")] private ReelMarker firstMarker = ReelMarker.Circle;
        [SerializeField, FormerlySerializedAs("requiredRight")] private ReelMarker secondMarker = ReelMarker.Bar;
        [SerializeField, FormerlySerializedAs("requiredLeft")] private ReelMarker thirdMarker = ReelMarker.Triangle;
        [SerializeField] private Step[] guidance = Array.Empty<Step>();

        public string OpeningTitle => openingTitle;
        public string OpeningBody => openingBody;
        public string ChartTitle => chartTitle;
        public string ChartBody => chartBody;
        public string RecordTitle => recordTitle;
        public string RecordBody => recordBody;
        public string ReaderOrder => $"LEITOR\n{(int)firstPosition + 1} → {(int)secondPosition + 1} → {(int)thirdPosition + 1}";

        public bool Matches(ReelMarker left, ReelMarker middle, ReelMarker right)
        {
            return firstPosition != secondPosition && firstPosition != thirdPosition && secondPosition != thirdPosition &&
                At(firstPosition) == firstMarker && At(secondPosition) == secondMarker && At(thirdPosition) == thirdMarker;

            ReelMarker? At(ArchivePosition position) => position switch
            {
                ArchivePosition.Position1 => left,
                ArchivePosition.Position2 => middle,
                ArchivePosition.Position3 => right,
                _ => null
            };
        }

        internal Step GuidanceFor(ArchiveGoal goal)
        {
            foreach (var step in guidance)
            {
                if (step.Goal == goal)
                    return step;
            }

            return null;
        }

        public static string NameOf(ReelMarker marker) => marker switch
        {
            ReelMarker.Triangle => "Triângulo",
            ReelMarker.Circle => "Círculo",
            _ => "Barra"
        };
    }
}
