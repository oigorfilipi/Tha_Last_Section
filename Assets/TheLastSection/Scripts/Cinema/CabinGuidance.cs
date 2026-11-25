using System;
using UnityEngine;

namespace TheLastSection
{
    internal enum CabinGoal
    {
        FindBooth,
        ReadProgramme,
        SearchBooth,
        ReturnToPresent,
        EnterTechnicalArea,
        OpenPassage,
        RestoreProjection,
        WaitForCompartment,
        FindFragment,
        Exit
    }

    [CreateAssetMenu(menuName = "The Last Section/Orientação da Cabine", fileName = "OrientacaoCabine")]
    public sealed class CabinGuidance : ScriptableObject
    {
        [Serializable]
        internal sealed class Step
        {
            internal const int LastLevel = 3;

            [SerializeField] private CabinGoal goal;
            [SerializeField] private string objective;
            [SerializeField, TextArea(2, 4)] private string subtleHint;
            [SerializeField, TextArea(2, 4)] private string specificHint;
            [SerializeField, TextArea(2, 4)] private string directHint;

            internal CabinGoal Goal => goal;
            internal string Objective => objective;
            internal bool HasHints => !string.IsNullOrWhiteSpace(subtleHint);

            internal string HintAt(int level) => level switch
            {
                1 => subtleHint,
                2 => specificHint,
                _ => directHint
            };
        }

        [SerializeField] private Step[] steps = Array.Empty<Step>();

        internal Step For(CabinGoal goal)
        {
            foreach (var step in steps)
            {
                if (step.Goal == goal)
                    return step;
            }

            return null;
        }
    }
}
