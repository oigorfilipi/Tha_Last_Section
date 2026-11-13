using UnityEngine;

namespace TheLastSection
{
    public sealed class ArchiveSlotDisplay : MonoBehaviour
    {
        [SerializeField] private GameObject triangle;
        [SerializeField] private GameObject circle;
        [SerializeField] private GameObject bar;
        [SerializeField] private GameObject selection;

        public void Show(ReelMarker marker, bool selected)
        {
            triangle.SetActive(marker == ReelMarker.Triangle);
            circle.SetActive(marker == ReelMarker.Circle);
            bar.SetActive(marker == ReelMarker.Bar);
            selection.SetActive(selected);
        }
    }
}
