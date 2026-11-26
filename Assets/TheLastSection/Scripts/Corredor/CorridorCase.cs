using System;
using UnityEngine;

namespace TheLastSection
{
    internal enum CorridorGoal { FindFlashlight, FindNote, FollowRoute, ReadRecord }

    [CreateAssetMenu(menuName = "The Last Section/Caso do corredor", fileName = "CasoCorredor")]
    public sealed class CorridorCase : ScriptableObject
    {
        [Serializable]
        internal sealed class Step
        {
            [SerializeField] private CorridorGoal goal;
            [SerializeField] private string objective;
            [SerializeField, TextArea(2, 4)] private string subtleHint;
            [SerializeField, TextArea(2, 4)] private string specificHint;
            [SerializeField, TextArea(2, 4)] private string directHint;

            internal CorridorGoal Goal => goal;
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
        [SerializeField, TextArea(3, 8)] private string openingBodyWithFlashlight;
        [SerializeField] private string routeNoteTitle;
        [SerializeField, TextArea(3, 8)] private string routeNoteBody;
        [SerializeField] private string recordTitle;
        [SerializeField, TextArea(3, 8)] private string recordBody;
        [SerializeField] private Step[] guidance = Array.Empty<Step>();

        public string OpeningTitle => openingTitle;
        public string OpeningBody => openingBody;
        public string OpeningBodyWithFlashlight => openingBodyWithFlashlight;
        public string RouteNoteTitle => routeNoteTitle;
        public string RouteNoteBody => routeNoteBody;
        public string RecordTitle => recordTitle;
        public string RecordBody => recordBody;

        internal Step GuidanceFor(CorridorGoal goal)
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
