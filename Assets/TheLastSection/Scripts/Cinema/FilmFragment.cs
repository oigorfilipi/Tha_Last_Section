using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class FilmFragment : MonoBehaviour
    {
        [SerializeField] private CinemaRun run;

        private bool collected;

        private void OnTriggerEnter(Collider other)
        {
            if (collected || !other.TryGetComponent<FirstPersonController>(out _) || !run.TryCollectFragment())
                return;

            collected = true;
            gameObject.SetActive(false);
        }
    }
}
