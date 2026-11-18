using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class CabinEraCamera : MonoBehaviour
    {
        [SerializeField] private CinemaProjector projector;

        public bool IsPast => isActiveAndEnabled && projector != null && projector.CurrentEra == CinemaEra.Past;
    }
}
