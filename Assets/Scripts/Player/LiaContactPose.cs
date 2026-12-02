using System;
using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(40)]
    public sealed class LiaContactPose : MonoBehaviour
    {
        [Serializable]
        private sealed class Arm
        {
            public Transform shoulder;
            public Transform elbow;
            public Transform hand;
        }

        [SerializeField] private PushRigidbody pushing;
        [SerializeField] private PlayerFlashlight flashlight;
        [SerializeField] private Transform player;
        [SerializeField] private Transform chest;
        [SerializeField] private Arm left;
        [SerializeField] private Arm right;
        [SerializeField, Range(0f, 1f)] private float contactWeight;

        private Transform surface;
        private Vector3 localPoint;
        private Vector3 localNormal;
        private float contactEnds;
        private float pushBlend;
        private Vector3 leftPush;
        private Vector3 rightPush;
        private Vector3 pushNormal;
        private Quaternion sampledChestRotation;
        private bool leaning;

        internal void BeginContact(RaycastHit hit)
        {
            ClearContact();
            if (hit.collider == null)
                return;

            surface = hit.transform;
            localPoint = surface.InverseTransformPoint(hit.point);
            localNormal = surface.InverseTransformDirection(hit.normal);
            contactEnds = Time.time + .85f;
        }

        internal void ClearContact() => surface = null;

        private void LateUpdate()
        {
            if (PauseMenu.IsPaused)
                return;

            var carryingLight = flashlight.IsHeld;
            var hasPush = pushing.TryGetPushContact(out var collider, out var point, out var normal) &&
                UpdatePushTargets(collider, point, normal);
            pushBlend = Mathf.MoveTowards(pushBlend, hasPush ? 1f : 0f, Time.deltaTime * (hasPush ? 9f : 13f));
            if (pushBlend > .001f)
            {
                var approach = Mathf.Clamp01(Vector3.Dot(player.forward, -pushNormal));
                var lean = Quaternion.AngleAxis(24f * approach * pushBlend,
                    Vector3.Cross(Vector3.up, -pushNormal));
                sampledChestRotation = chest.localRotation;
                chest.rotation = lean * chest.rotation;
                leaning = true;
                Solve(left, leftPush, -player.right, pushBlend);
                if (!carryingLight)
                    Solve(right, rightPush, player.right, pushBlend);
                return;
            }

            if (surface == null || contactWeight <= .001f || Time.time > contactEnds)
                return;

            var handTarget = surface.TransformPoint(localPoint) + surface.TransformDirection(localNormal) * .036f;
            if (Vector3.Dot(handTarget - player.position, player.forward) < .10f)
                return;

            var useLeft = carryingLight || Vector3.Dot(handTarget - player.position, player.right) < -.16f;
            Solve(useLeft ? left : right, handTarget, useLeft ? -player.right : player.right, contactWeight, true);
        }

        private bool UpdatePushTargets(Collider collider, Vector3 hit, Vector3 normal)
        {
            normal = Vector3.ProjectOnPlane(normal, Vector3.up).normalized;
            if (normal.sqrMagnitude < .5f)
                return false;

            var bounds = collider.bounds;
            var tangent = Vector3.Cross(normal, Vector3.up);
            if (Vector3.Dot(tangent, player.right) < 0f)
                tangent = -tangent;

            var width = Mathf.Abs(tangent.x) * bounds.size.x + Mathf.Abs(tangent.z) * bounds.size.z;
            var spacing = Mathf.Clamp(width * .24f, .06f, .17f);
            var sideOffset = Mathf.Clamp(Vector3.Dot(hit - bounds.center, tangent), -width * .22f, width * .22f);
            var face = collider.ClosestPoint(bounds.center + normal * bounds.extents.magnitude * 2f);
            face += tangent * sideOffset;
            // Find the upper edge that the hands can bear against.
            face.y = Mathf.Lerp(bounds.min.y, bounds.max.y, .955f);
            pushNormal = normal;
            leftPush = SurfacePoint(collider, face - tangent * spacing, normal);
            rightPush = SurfacePoint(collider, face + tangent * spacing, normal);
            return true;
        }

        private static Vector3 SurfacePoint(Collider collider, Vector3 point, Vector3 normal) =>
            collider.ClosestPoint(point + normal * .20f) + normal * .035f;

        private static void Solve(Arm arm, Vector3 desired, Vector3 outward, float weight, bool nearOnly = false)
        {
            var shoulder = arm.shoulder.position;
            var upperLength = Vector3.Distance(shoulder, arm.elbow.position);
            var lowerLength = Vector3.Distance(arm.elbow.position, arm.hand.position);
            var maxReach = upperLength + lowerLength - .015f;
            var desiredDistance = Vector3.Distance(shoulder, desired);
            if (maxReach <= .06f || nearOnly && desiredDistance > maxReach + .20f)
                return;

            if (nearOnly)
                weight *= 1f - Mathf.InverseLerp(maxReach + .04f, maxReach + .20f, desiredDistance);

            var offset = Vector3.Lerp(arm.hand.position, desired, weight) - shoulder;
            if (offset.sqrMagnitude < .0001f)
                return;

            var direction = offset.normalized;
            var distance = Mathf.Clamp(offset.magnitude, Mathf.Abs(upperLength - lowerLength) + .012f, maxReach);
            var bend = Vector3.ProjectOnPlane(outward * .62f - Vector3.up, direction).normalized;
            var along = (upperLength * upperLength + distance * distance - lowerLength * lowerLength) / (2f * distance);
            var lateral = Mathf.Sqrt(Mathf.Max(0f, upperLength * upperLength - along * along));
            var wristRotation = arm.hand.rotation;
            Turn(arm.shoulder, arm.elbow, shoulder + direction * along + bend * lateral);
            Turn(arm.elbow, arm.hand, shoulder + direction * distance);
            arm.hand.rotation = Quaternion.RotateTowards(wristRotation, arm.hand.rotation, 48f * weight);
        }

        private static void Turn(Transform bone, Transform next, Vector3 position)
        {
            bone.rotation = Quaternion.FromToRotation(next.position - bone.position, position - bone.position) * bone.rotation;
        }

        private void Update()
        {
            // Take off our additive torso adjustment before the Animator samples the next pose.
            if (leaning)
                chest.localRotation = sampledChestRotation;
            leaning = false;
        }
    }
}
