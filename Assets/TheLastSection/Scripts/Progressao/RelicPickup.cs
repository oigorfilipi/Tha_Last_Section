using UnityEngine;

namespace TheLastSection
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class RelicPickup : CinemaInteractable
    {
        [SerializeField] private AchievementDefinition achievement;
        [SerializeField] private AchievementToast notification;
        [SerializeField] private string pickupPrompt;

        public override string Prompt => pickupPrompt;

        private void OnEnable()
        {
            if (achievement.IsUnlocked)
                gameObject.SetActive(false);
        }

        public override void Interact() => InteractWithGesture();

        internal override LiaGesture? InteractWithGesture()
        {
            if (!isActiveAndEnabled || !achievement.TryUnlock())
                return null;

            notification?.Show(achievement);
            AchievementCatalog.SyncDiscoveries(discovered: true);
            gameObject.SetActive(false);
            return LiaGesture.Collect;
        }
    }
}
