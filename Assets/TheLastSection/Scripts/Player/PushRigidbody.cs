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

        internal bool HasPushContact => Time.time - lastContact < .11f;

        internal void ClearPushContact() => lastContact = float.NegativeInfinity;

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
            var speedAvailable = maxPushSpeed - Vector3.Dot(body.linearVelocity, direction);
            if (speedAvailable <= 0f || !pushedBodies.Add(body))
                return;

            var impulse = Mathf.Min(pushForce * Time.deltaTime, body.mass * speedAvailable);
            body.AddForce(direction * impulse, ForceMode.Impulse);
        }
    }
}
