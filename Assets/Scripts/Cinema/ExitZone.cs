using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class ExitZone : MonoBehaviour
    {
        [SerializeField] private CinemaRun run;

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<FirstPersonController>(out _))
                run.TryExit();
        }
    }
}
