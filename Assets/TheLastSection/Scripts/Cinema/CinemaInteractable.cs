using UnityEngine;

namespace TheLastSection
{
    public abstract class CinemaInteractable : MonoBehaviour
    {
        public abstract string Prompt { get; }

        public abstract void Interact();
    }
}
