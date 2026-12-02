using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    public sealed class NpcRoutine : MonoBehaviour
    {
        [SerializeField] private Transform model;
        [SerializeField] private Vector3 modelForward = Vector3.forward;
        [SerializeField, Min(1f)] private float turnSpeed = 220f;

        private Quaternion targetRotation;
        private bool turning;

        internal void TalkTo(Transform player)
        {
            var toward = Vector3.ProjectOnPlane(player.position - model.position, Vector3.up);
            if (toward.sqrMagnitude < .001f)
                return;

            var forward = Vector3.ProjectOnPlane(model.TransformDirection(modelForward), Vector3.up);
            var yaw = Vector3.SignedAngle(forward, toward, Vector3.up);
            targetRotation = Quaternion.AngleAxis(yaw, Vector3.up) * model.rotation;
            turning = true;
        }

        private void Update()
        {
            if (!turning || PauseMenu.IsPaused)
                return;

            model.rotation = Quaternion.RotateTowards(model.rotation, targetRotation, turnSpeed * Time.deltaTime);
            turning = Quaternion.Angle(model.rotation, targetRotation) > .05f;
        }

        private void OnDisable() => turning = false;
    }
}
