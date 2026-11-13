using System;
using UnityEngine;

namespace TheLastSection
{
    [CreateAssetMenu(menuName = "The Last Section/Caso da última sessão", fileName = "CasoUltimaSessao")]
    public sealed class FinaleCase : ScriptableObject
    {
        [Serializable]
        public sealed class Shot
        {
            [SerializeField] private Texture2D image;
            [SerializeField] private string title;
            [SerializeField, TextArea(2, 4)] private string line;
            [SerializeField, Min(1f)] private float seconds = 5f;

            public Texture2D Image => image;
            public string Title => title;
            public string Line => line;
            public float Seconds => seconds;
        }

        [SerializeField] private string openingTitle;
        [SerializeField, TextArea(3, 8)] private string openingBody;
        [SerializeField] private string cueTitle;
        [SerializeField] private ArchiveCase archiveCase;
        [SerializeField] private string endingTitle;
        [SerializeField, TextArea(3, 8)] private string endingBody;
        [SerializeField] private Shot[] shots;

        public string OpeningTitle => openingTitle;
        public string OpeningBody => openingBody;
        public string CueTitle => cueTitle;
        public string CueBody => archiveCase.RecordBody;
        public string EndingTitle => endingTitle;
        public string EndingBody => endingBody;
        public int ShotCount => shots.Length;
        public Texture2D EndingImage => ShotCount > 0 ? shots[ShotCount - 1].Image : null;
        public Shot ShotAt(int index) => shots[index];
    }
}
