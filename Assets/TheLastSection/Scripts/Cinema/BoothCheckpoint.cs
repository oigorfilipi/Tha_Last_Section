using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class BoothCheckpoint : MonoBehaviour
    {
        [SerializeField] private GameObject arrivalIndicator;

        public bool Reached { get; private set; }

        private void OnTriggerEnter(Collider other)
        {
            if (Reached || !other.TryGetComponent<FirstPersonController>(out _))
                return;

            Reached = true;
            arrivalIndicator.SetActive(true);
        }
    }
}
