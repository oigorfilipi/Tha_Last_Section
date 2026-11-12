using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PushRigidbody : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float pushForce = 55f;
        [SerializeField, Min(0f)] private float maxPushSpeed = 2.5f;

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            var body = hit.collider.attachedRigidbody;
            if (body == null || body.isKinematic)
                return;

            var direction = Vector3.ProjectOnPlane(hit.moveDirection, Vector3.up).normalized;
            if (Vector3.Dot(direction, -hit.normal) > 0.1f &&
                Vector3.Dot(body.linearVelocity, direction) < maxPushSpeed)
                body.AddForce(direction * pushForce, ForceMode.Force);
        }
    }
}
