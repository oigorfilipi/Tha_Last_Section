using UnityEngine;

namespace TheLastSection
{
    internal sealed class PlayerRaycast
    {
        private readonly Transform player;
        private readonly RaycastHit[] hits = new RaycastHit[8];

        public PlayerRaycast(Transform player)
        {
            this.player = player;
        }

        public bool TryHit(Ray ray, float distance, out RaycastHit hit)
        {
            const int layerMask = Physics.DefaultRaycastLayers;
            const QueryTriggerInteraction triggers = QueryTriggerInteraction.Ignore;
            if (!Physics.Raycast(ray, out hit, distance, layerMask, triggers))
                return false;
            if (!BelongsToPlayer(hit.collider))
                return true;

            // NonAlloc results are unordered and can omit the nearest hit if the buffer fills.
            var candidates = hits;
            var count = Physics.RaycastNonAlloc(ray, candidates, distance, layerMask, triggers);
            if (count == candidates.Length)
            {
                candidates = Physics.RaycastAll(ray, distance, layerMask, triggers);
                count = candidates.Length;
            }

            hit = default;
            var nearest = distance;
            for (var index = 0; index < count; index++)
            {
                var candidate = candidates[index];
                if (candidate.distance > nearest || BelongsToPlayer(candidate.collider))
                    continue;
                nearest = candidate.distance;
                hit = candidate;
            }

            return hit.collider != null;
        }

        private bool BelongsToPlayer(Collider collider) =>
            collider.transform == player || collider.transform.IsChildOf(player);
    }
}
