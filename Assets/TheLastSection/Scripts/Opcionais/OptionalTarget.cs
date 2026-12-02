using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider))]
    public sealed class OptionalTarget : MonoBehaviour
    {
        [SerializeField] private CinemaInteractable action;

        internal CinemaInteractable Action => action;
    }
}
