using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class DepotCrateBay : MonoBehaviour
    {
        [SerializeField] private Rigidbody crate;
        [SerializeField] private Transform presentCrate;
        [SerializeField] private GameObject parkedIndicator;

        private BoxCollider bay;
        private Pose initialCrate;
        private Pose initialPresent;

        public bool IsParked { get; private set; }

        private void Awake()
        {
            bay = GetComponent<BoxCollider>();
            initialCrate = new Pose(crate.position, crate.rotation);
            initialPresent = new Pose(presentCrate.position, presentCrate.rotation);
        }

        private void OnTriggerStay(Collider other)
        {
            if (IsParked || other.attachedRigidbody != crate || !bay.bounds.Contains(crate.worldCenterOfMass))
                return;

            crate.linearVelocity = Vector3.zero;
            crate.angularVelocity = Vector3.zero;
            crate.isKinematic = true;
            crate.position = transform.position;
            crate.rotation = transform.rotation;
            presentCrate.SetPositionAndRotation(transform.position, transform.rotation);
            parkedIndicator.SetActive(true);
            IsParked = true;
        }

        public void ResetCrate()
        {
            crate.isKinematic = false;
            crate.linearVelocity = Vector3.zero;
            crate.angularVelocity = Vector3.zero;
            crate.position = initialCrate.position;
            crate.rotation = initialCrate.rotation;
            crate.WakeUp();
            presentCrate.SetPositionAndRotation(initialPresent.position, initialPresent.rotation);
            parkedIndicator.SetActive(false);
            IsParked = false;
        }
    }
}
