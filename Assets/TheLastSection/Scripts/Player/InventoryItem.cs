using UnityEngine;

namespace TheLastSection
{
    [CreateAssetMenu(menuName = "The Last Section/Item de inventário")]
    public sealed class InventoryItem : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;

        public string Id => id;
        public string DisplayName => displayName;
    }
}
