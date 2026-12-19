using System;
using System.Collections.Generic;
using UnityEngine;

namespace Blackout.Core
{
    [CreateAssetMenu(fileName = "NewLootTable", menuName = "Data/Items/Loot Table", order = 101)]
    public class LootTable : ScriptableObject
    {
        [Header("Loot Entries")]
        [SerializeField] private LootEntry[] _entries = Array.Empty<LootEntry>();

        [Header("Random Seed")]
        [SerializeField] private int _seed = 0;

        [Header("Scavenge Settings")]
        [SerializeField] private float _timeCostSeconds = 1.0f;

        private readonly System.Random _rng = new();

        /// <summary>
        /// Gets the time cost for scavenge interactions in seconds.
        /// </summary>
        public float TimeCostSeconds => _timeCostSeconds;

        /// <summary>
        /// Gets the entries in this table
        /// </summary>
        public IReadOnlyList<LootEntry> Entries => _entries;

        /// <summary>
        /// Gets the random seed for deterministic rolling
        /// </summary>
        public int Seed => _seed;

        /// <summary>
        /// Rolls the loot table and returns a list of item quantities to add.
        /// Each entry has an independent chance to drop based on its chance (as percentage 0-100).
        /// Uses seeded random for deterministic output when seed != 0.
        /// </summary>
        /// <returns>List of (ItemId, quantity) tuples, or empty list if no entries</returns>
        public List<(ItemId itemId, int quantity)> Roll()
        {
            var result = new List<(ItemId, int)>();

            if (_entries == null || _entries.Length == 0)
                return result;

            // Use seeded RNG if seed is set
            var rng = _seed != 0 ? new System.Random(_seed) : _rng;

            // Each entry independently rolls for a chance to drop
            // Chance represents percentage chance (0-100), with >100 meaning guaranteed drop
            foreach (var entry in _entries)
            {
                if (entry.Chance <= 0) continue;

                // Chance is treated as a percentage (e.g., 50 = 50% chance)
                // Roll 0-999 for precision, threshold = chance * 10 (50 -> 500 = 50%)
                int roll = rng.Next(0, 1000);
                int chanceThreshold = Math.Min(1000, entry.Chance * 10);

                if (roll < chanceThreshold)
                {
                    // Entry selected - add to result
                    int qty = Math.Max(1, entry.Quantity);
                    result.Add((entry.ItemId, qty));
                }
            }

            return result;
        }

        /// <summary>
        /// Normalizes chances so they sum to a valid total.
        /// Call this in editor to fix chance distribution issues.
        /// </summary>
        public void NormalizeWeights(int minChance = 1)
        {
            if (_entries == null || _entries.Length == 0) return;

            long totalChance = 0;
            foreach (var entry in _entries)
            {
                totalChance += Math.Max(0, entry.Chance);
            }

            if (totalChance == 0)
            {
                // Set all chances to minimum if all were zero
                for (int i = 0; i < _entries.Length; i++)
                {
                    _entries[i] = new LootEntry(_entries[i].ItemId, _entries[i].Quantity, minChance);
                }
                return;
            }

            // Scale chances proportionally but ensure minimum
            float scale = (float)minChance / totalChance;
            for (int i = 0; i < _entries.Length; i++)
            {
                var entry = _entries[i];
                int newChance = Math.Max(minChance, (int)(entry.Chance * scale));
                _entries[i] = new LootEntry(entry.ItemId, entry.Quantity, newChance);
            }
        }

#if UNITY_EDITOR
        [ContextMenu("Normalize Weights")]
        private void NormalizeWeightsEditor()
        {
            NormalizeWeights();
        }
#endif
    }

    [Serializable]
    public struct LootEntry : IEquatable<LootEntry>
    {
        [SerializeField] private ItemId _itemId;
        [SerializeField] private int _quantity;
        [SerializeField] private int _chance;

        public ItemId ItemId => _itemId;
        public int Quantity => _quantity;
        public int Chance => _chance;

        public LootEntry(ItemId itemId, int quantity, int chance)
        {
            _itemId = itemId;
            _quantity = quantity;
            _chance = chance;
        }

        public bool Equals(LootEntry other) => _itemId.Equals(other._itemId);
        public override bool Equals(object obj) => obj is LootEntry other && Equals(other);
        public override int GetHashCode() => _itemId.GetHashCode();
    }
}
