using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class CartPressurePlate : MonoBehaviour
    {
        private static readonly int OpenState = Animator.StringToHash("Base Layer.Abrir");

        [SerializeField] private Transform cart;
        [SerializeField] private Animator gateAnimator;
        [SerializeField] private BoxCollider gateBlocker;
        [SerializeField] private Renderer plateSurface;
        [SerializeField] private Material activeMaterial;

        public bool IsOpen { get; private set; }

        private void OnTriggerEnter(Collider other)
        {
            if (IsOpen || other.attachedRigidbody == null || other.attachedRigidbody.transform != cart)
                return;

            IsOpen = true;
            plateSurface.sharedMaterial = activeMaterial;
            gateBlocker.enabled = false;
            gateAnimator.Play(OpenState, 0, 0f);
        }
    }
}
