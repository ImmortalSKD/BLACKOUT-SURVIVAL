using System;
using System.Collections.Generic;
using UnityEngine;
using Blackout.Inventory;

namespace Blackout.Core
{
    [CreateAssetMenu(menuName = "Blackout/Loot table")]
    public sealed class LootTable : ScriptableObject
    {
        [Serializable]
        public struct LootEntry
        {
            public ItemDefinition item;
            [Range(0, 100)] public int chance;
            public int min, max;
        }

        public LootEntry[] entries = Array.Empty<LootEntry>();
        public int seed;
        [Min(0)] public float timeCostSeconds = 12;
        public List<(ItemId itemId, int quantity)> Roll(int attempt = 0)
        {
            var result = new List<(ItemId, int)>();
            var rng = new System.Random(unchecked(seed + attempt * 7919));
            foreach (var entry in entries)
            {
                if (!entry.item || string.IsNullOrWhiteSpace(entry.item.Id.Value) ||
                    entry.chance < 0 || entry.chance > 100 || entry.min < 1 ||
                    entry.max < entry.min || entry.max > 10000)
                    throw new ArgumentException("Invalid loot definition");
                if (rng.Next(100) < entry.chance)
                    result.Add((entry.item.Id, rng.Next(entry.min, entry.max + 1)));
            }
            return result;
        }
    }
}
