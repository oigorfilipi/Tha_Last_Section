using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class DepotCrateBay : MonoBehaviour
    {
        [SerializeField] private Rigidbody crate;
        [SerializeField] private Transform presentCrate;
        [SerializeField] private GameObject parkedIndicator;

        private const float ContactTolerance = 0.005f;
        private readonly Collider[] parkingHits = new Collider[16];

        private BoxCollider bay;
        private BoxCollider crateShape;
        private Pose initialCrate;
        private Pose initialPresent;

        public bool IsParked { get; private set; }
        public bool IsBlocked { get; private set; }

        private void Awake()
        {
            bay = GetComponent<BoxCollider>();
            crateShape = crate.GetComponent<BoxCollider>();
            initialCrate = new Pose(crate.position, crate.rotation);
            initialPresent = new Pose(presentCrate.position, presentCrate.rotation);
        }

        internal bool ContainsCrateFrom(DepotCrateBay other)
        {
            return isActiveAndEnabled && !IsParked && bay.bounds.Contains(other.crate.worldCenterOfMass);
        }

        private void OnTriggerStay(Collider other)
        {
            if (IsParked || other.attachedRigidbody != crate)
                return;

            var isInsideBay = bay.bounds.Contains(crate.worldCenterOfMass);
            IsBlocked = isInsideBay && !HasParkingSpace();
            if (!isInsideBay || IsBlocked)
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

        private void OnTriggerExit(Collider other)
        {
            if (other.attachedRigidbody == crate)
                IsBlocked = false;
        }

        private bool HasParkingSpace()
        {
            if (crateShape == null)
                return false;

            var scale = crateShape.transform.lossyScale;
            var sizeScale = new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
            var center = transform.position + transform.rotation * Vector3.Scale(crateShape.center, scale);
            var halfSize = Vector3.Scale(crateShape.size, sizeScale) * 0.5f;
            halfSize = Vector3.Max(Vector3.zero, halfSize - Vector3.one * ContactTolerance);
            var count = Physics.OverlapBoxNonAlloc(center, halfSize, parkingHits, transform.rotation,
                Physics.AllLayers, QueryTriggerInteraction.Ignore);

            for (var index = 0; index < count; index++)
            {
                var hit = parkingHits[index];
                if (hit.attachedRigidbody != crate &&
                    !Physics.GetIgnoreLayerCollision(crateShape.gameObject.layer, hit.gameObject.layer) &&
                    !Physics.GetIgnoreCollision(crateShape, hit))
                    return false;
            }

            return count < parkingHits.Length;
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
            IsBlocked = false;
        }
    }
}
