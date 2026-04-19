using CrashKonijn.Agent.Core;
using CrashKonijn.Agent.Runtime;
using FarmingGoap.Behaviours;
using UnityEngine;

namespace FarmingGoap.Actions
{
    internal static class CropTargeting
    {
        public static CropBehaviour ResolveCropTarget(
            IMonoAgent agent,
            ITarget target,
            System.Func<CropBehaviour, bool> fallbackPredicate,
            string goalType,
            out bool usedFallback)
        {
            usedFallback = false;

            if (agent == null || target == null)
                return null;

            var colliders = Physics2D.OverlapCircleAll(target.Position, 1f);
            CropBehaviour bestMatch = null;
            float bestDistSqr = float.MaxValue;

            foreach (var col in colliders)
            {
                var crop = col.GetComponent<CropBehaviour>();
                if (crop == null)
                    continue;

                if (fallbackPredicate != null && !fallbackPredicate(crop))
                    continue;

                float distSqr = (crop.transform.position - target.Position).sqrMagnitude;
                if (distSqr < bestDistSqr)
                {
                    bestDistSqr = distSqr;
                    bestMatch = crop;
                }
            }

            _ = goalType;
            return bestMatch;
        }
    }
}
