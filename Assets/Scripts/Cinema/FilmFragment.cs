using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class FilmFragment : MonoBehaviour
    {
        [SerializeField] private CinemaRun run;

        public bool IsCollected { get; private set; }

        private void OnTriggerEnter(Collider other) => TryCollect(other);

        private void OnTriggerStay(Collider other) => TryCollect(other);

        private void TryCollect(Collider other)
        {
            if (IsCollected || !other.TryGetComponent<FirstPersonController>(out _) || !run.TryCollectFragment())
                return;

            IsCollected = true;
            gameObject.SetActive(false);
            other.GetComponent<LiaGestures>()?.CollectItem();
        }
    }
}
