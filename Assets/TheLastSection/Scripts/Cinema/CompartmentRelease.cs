using UnityEngine;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Animator))]
    public sealed class CompartmentRelease : MonoBehaviour
    {
        private static readonly int OpenState = Animator.StringToHash("Base Layer.Abrir");

        [SerializeField] private GameObject contents;

        public bool IsOpen => contents.activeSelf;

        public void Open()
        {
            GetComponent<Animator>().Play(OpenState, 0, 0f);
        }

        // Called by the opening clip once the moving cover clears the compartment.
        public void RevealContents()
        {
            contents.SetActive(true);
        }

        // Keep the event name used by the Cabin clip.
        public void RevealFragment() => RevealContents();
    }
}
