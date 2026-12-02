using System.Collections.Generic;
using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PushRigidbody : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float pushForce = 55f;
        [SerializeField, Min(0f)] private float maxPushSpeed = 2.5f;

        private readonly HashSet<Rigidbody> pushedBodies = new HashSet<Rigidbody>();
        private Vector3 direction;
        private float lastContact = float.NegativeInfinity;
        private Collider surface;
        private Vector3 localContact;
        private Vector3 localNormal;

        internal bool HasPushContact => surface != null && surface.enabled &&
            surface.gameObject.activeInHierarchy && Time.time - lastContact < .11f;

        internal void ClearPushContact()
        {
            lastContact = float.NegativeInfinity;
            surface = null;
        }

        internal bool TryGetPushContact(out Collider collider, out Vector3 point, out Vector3 normal)
        {
            collider = surface;
            point = default;
            normal = default;
            if (!HasPushContact)
                return false;

            point = surface.transform.TransformPoint(localContact);
            normal = surface.transform.TransformDirection(localNormal);
            return true;
        }

        internal void BeginMove(Vector3 horizontalVelocity)
        {
            direction = horizontalVelocity.normalized;
            pushedBodies.Clear();
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            var body = hit.collider.attachedRigidbody;
            if (!isActiveAndEnabled || body == null || body.isKinematic || Vector3.Dot(direction, hit.normal) >= -0.1f)
                return;

            lastContact = Time.time;
            surface = hit.collider;
            localContact = surface.transform.InverseTransformPoint(hit.point);
            localNormal = surface.transform.InverseTransformDirection(hit.normal);
            var speedAvailable = maxPushSpeed - Vector3.Dot(body.linearVelocity, direction);
            if (speedAvailable <= 0f || !pushedBodies.Add(body))
                return;

            var impulse = Mathf.Min(pushForce * Time.deltaTime, body.mass * speedAvailable);
            body.AddForce(direction * impulse, ForceMode.Impulse);
        }
    }
}
