using UnityEngine;

namespace TheLastSection
{
    public enum ReelMarker { Triangle, Circle, Bar }

    [CreateAssetMenu(menuName = "The Last Section/Caso do arquivo", fileName = "CasoArquivo")]
    public sealed class ArchiveCase : ScriptableObject
    {
        [SerializeField] private string openingTitle;
        [SerializeField, TextArea(3, 8)] private string openingBody;
        [SerializeField] private string chartTitle;
        [SerializeField, TextArea(3, 8)] private string chartBody;
        [SerializeField] private string recordTitle;
        [SerializeField, TextArea(3, 8)] private string recordBody;
        [SerializeField] private ReelMarker requiredLeft;
        [SerializeField] private ReelMarker requiredMiddle = ReelMarker.Circle;
        [SerializeField] private ReelMarker requiredRight = ReelMarker.Bar;

        public string OpeningTitle => openingTitle;
        public string OpeningBody => openingBody;
        public string ChartTitle => chartTitle;
        public string ChartBody => chartBody;
        public string RecordTitle => recordTitle;
        public string RecordBody => recordBody;

        public bool Matches(ReelMarker left, ReelMarker middle, ReelMarker right) =>
            left == requiredLeft && middle == requiredMiddle && right == requiredRight;

        public static string NameOf(ReelMarker marker) => marker switch
        {
            ReelMarker.Triangle => "Triângulo",
            ReelMarker.Circle => "Círculo",
            _ => "Barra"
        };
    }
}
