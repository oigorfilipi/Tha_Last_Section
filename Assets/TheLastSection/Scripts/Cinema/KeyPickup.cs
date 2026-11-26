using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class KeyPickup : MonoBehaviour
    {
        [SerializeField] private CinemaRun run;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent<FirstPersonController>(out _) || !run.TryCollectKey())
                return;

            gameObject.SetActive(false);
            other.GetComponent<LiaGestures>()?.CollectItem();
        }
    }
}
