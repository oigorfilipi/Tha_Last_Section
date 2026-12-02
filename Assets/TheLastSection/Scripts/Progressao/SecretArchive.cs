using System;
using UnityEngine;

namespace TheLastSection
{
    public sealed class SecretArchive : ScriptableObject
    {
        [SerializeField] private SecretDefinition[] items = Array.Empty<SecretDefinition>();

        private static SecretArchive current;
        internal static SecretArchive Current => current != null ? current :
            current = Resources.Load<SecretArchive>("Colecao");
        internal SecretDefinition[] Items => items;

        internal int Found(SecretCategory category)
        {
            var count = 0;
            foreach (var item in items)
                if (item != null && item.Category == category && item.IsDiscovered)
                    count++;
            return count;
        }
    }
}
