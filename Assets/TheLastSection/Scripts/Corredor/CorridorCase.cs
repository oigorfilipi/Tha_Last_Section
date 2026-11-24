using UnityEngine;

namespace TheLastSection
{
    [CreateAssetMenu(menuName = "The Last Section/Caso do corredor", fileName = "CasoCorredor")]
    public sealed class CorridorCase : ScriptableObject
    {
        [SerializeField] private string openingTitle;
        [SerializeField, TextArea(3, 8)] private string openingBody;
        [SerializeField, TextArea(3, 8)] private string openingBodyWithFlashlight;
        [SerializeField] private string recordTitle;
        [SerializeField, TextArea(3, 8)] private string recordBody;

        public string OpeningTitle => openingTitle;
        public string OpeningBody => openingBody;
        public string OpeningBodyWithFlashlight => openingBodyWithFlashlight;
        public string RecordTitle => recordTitle;
        public string RecordBody => recordBody;
    }
}
