using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(45)]
    public sealed class LiaFlashlightGrip : MonoBehaviour
    {
        [SerializeField] private PlayerFlashlight flashlight;
        [SerializeField] private Transform view;
        [SerializeField] private Transform upperArm;
        [SerializeField] private Transform forearm;
        [SerializeField] private Transform hand;
        [SerializeField] private Transform grip;
        [SerializeField] private Transform beam;
        [SerializeField] private Vector3 aimOffset = new(.245f, -.245f, .34f);
        [SerializeField, Min(0f)] private float lensOffset = .12f;

        private PlayerRaycast raycast;
        private float reach;

        private void Awake() => raycast = new PlayerRaycast(transform);

        private void LateUpdate()
        {
            if (PauseMenu.IsPaused)
                return;

            reach = Mathf.MoveTowards(reach, flashlight.IsHeld ? 1f : 0f, Time.deltaTime * 7f);
            if (reach <= .001f)
                return;

            var shoulder = upperArm.position;
            var armLength = Vector3.Distance(shoulder, forearm.position);
            var forearmLength = Vector3.Distance(forearm.position, hand.position);
            var wished = Vector3.Lerp(hand.position, view.TransformPoint(aimOffset), reach);
            var offset = wished - shoulder;
            if (offset.sqrMagnitude <= .0001f)
                return;

            var direction = offset.normalized;
            var distance = Mathf.Clamp(offset.magnitude, Mathf.Abs(armLength - forearmLength) + .012f,
                armLength + forearmLength - .012f);
            var bend = Vector3.ProjectOnPlane(transform.right * .48f - transform.up, direction).normalized;
            var along = (armLength * armLength + distance * distance - forearmLength * forearmLength) / (2f * distance);
            var lateral = Mathf.Sqrt(Mathf.Max(0f, armLength * armLength - along * along));
            var elbow = shoulder + direction * along + bend * lateral;
            TurnBone(upperArm, forearm, elbow);
            TurnBone(forearm, hand, shoulder + direction * distance);
            var aligned = view.rotation * Quaternion.Inverse(grip.localRotation);
            hand.rotation = Quaternion.Slerp(hand.rotation, aligned, reach);

            // Allow the tool to touch a wall without moving the light to the other side.
            var aperture = grip.position + grip.forward * lensOffset;
            var toLens = aperture - view.position;
            if (raycast.TryHit(new Ray(view.position, toLens.normalized), toLens.magnitude, out var hit))
                aperture = view.position + toLens.normalized * Mathf.Max(.015f, hit.distance - .025f);
            beam.SetPositionAndRotation(aperture, view.rotation);
        }

        private static void TurnBone(Transform bone, Transform next, Vector3 point)
        {
            var rotation = Quaternion.FromToRotation(next.position - bone.position, point - bone.position);
            bone.rotation = rotation * bone.rotation;
        }
    }
}
