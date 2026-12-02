using UnityEngine;

namespace TheLastSection
{
    public sealed class NpcRoutine : MonoBehaviour
    {
        private static readonly int Walk = Animator.StringToHash("Caminhar");
        private static readonly int Gesture = Animator.StringToHash("Gesticular");

        [SerializeField] private Animator actor;
        [SerializeField] private Transform stop;
        [SerializeField, Min(.1f)] private float pace = .65f;
        [SerializeField, Min(.5f)] private float waitAtStop = 2.5f;

        private Vector3 home;
        private Quaternion restingRotation;
        private Transform listener;
        private float wait;
        private bool goingOut = true;

        private void Awake()
        {
            home = actor.transform.localPosition;
            restingRotation = actor.transform.localRotation;
            wait = waitAtStop;
        }

        private void Update()
        {
            if (PauseMenu.IsPaused)
                return;

            var body = actor.transform;
            if (listener != null)
            {
                Face(listener.position - body.position);
                return;
            }

            wait -= Time.deltaTime;
            if (wait > 0f)
            {
                body.localRotation = Quaternion.RotateTowards(body.localRotation, restingRotation, 150f * Time.deltaTime);
                return;
            }

            if (stop == null)
            {
                actor.SetTrigger(Gesture);
                wait = waitAtStop;
                return;
            }

            var destination = goingOut ? stop.localPosition : home;
            var offset = destination - body.localPosition;
            if (offset.sqrMagnitude < .004f)
            {
                goingOut = !goingOut;
                actor.SetBool(Walk, false);
                wait = waitAtStop;
                actor.SetTrigger(Gesture);
                return;
            }

            Face(transform.TransformVector(offset));
            var player = PlayerOptionalActions.Current;
            var next = Vector3.MoveTowards(body.localPosition, destination, pace * Time.deltaTime);
            var nearPlayer = player != null &&
                (transform.TransformPoint(next) - player.transform.position).sqrMagnitude < .62f * .62f;
            actor.SetBool(Walk, !nearPlayer);
            if (!nearPlayer)
                body.localPosition = next;
        }

        internal void TalkTo(Transform player)
        {
            listener = player;
            actor.SetBool(Walk, false);
            actor.SetTrigger(Gesture);
        }

        internal void ContinueRoutine()
        {
            listener = null;
            wait = waitAtStop;
        }

        private void Face(Vector3 offset)
        {
            offset.y = 0f;
            if (offset.sqrMagnitude < .001f)
                return;

            var body = actor.transform;
            body.rotation = Quaternion.RotateTowards(body.rotation, Quaternion.LookRotation(offset) * restingRotation, 220f * Time.deltaTime);
        }
    }
}
