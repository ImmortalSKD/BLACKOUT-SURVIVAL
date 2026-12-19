using System;
using System.Collections.Generic;
using Blackout.Core;

namespace Blackout.Inventory
{
    public sealed class InventoryService : IInventoryService
    {
        private readonly Dictionary<ItemId, int> _counts = new();
        private readonly int _initialCapacity;
        private int _capacity;
        private readonly object _lock = new();
        private readonly IEventBus _eventBus;

        public event Action<InventoryChangedEvent> OnChanged;

        public InventoryService(int initialCapacity = 100, IEventBus eventBus = null)
        {
            _initialCapacity = initialCapacity;
            _capacity = initialCapacity;
            _eventBus = eventBus;
        }

        public int GetCount(ItemId itemId)
        {
            if (itemId == null) throw new ArgumentNullException(nameof(itemId));
            lock (_lock)
            {
                return _counts.TryGetValue(itemId, out var count) ? count : 0;
            }
        }

        public int GetCapacity()
        {
            lock (_lock)
            {
                return _capacity;
            }
        }

        public void SetCapacity(int capacity)
        {
            if (capacity < 0) throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity cannot be negative.");
            lock (_lock)
            {
                _capacity = capacity;
            }
        }

        public bool CanAfford(ItemId itemId, int quantity)
        {
            if (itemId == null) throw new ArgumentNullException(nameof(itemId));
            if (quantity < 0) return false;
            if (quantity == 0) return true;
            lock (_lock)
            {
                return GetCountUnsafe(itemId) >= quantity;
            }
        }

        public void Add(ItemId itemId, int quantity, string reason = null)
        {
            if (itemId == null) throw new ArgumentNullException(nameof(itemId));
            if (quantity <= 0) return; // no-op: non-positive quantity, no state change, no event

            lock (_lock)
            {
                int currentCapacity = _capacity;
                int currentCount = GetCountUnsafe(itemId);

                // Check if at capacity (total stack slots) - no-op if already full
                int totalSlots = 0;
                foreach (var kvp in _counts)
                {
                    totalSlots += kvp.Value;
                }

                if (totalSlots >= currentCapacity)
                    return; // no-op: at capacity, no state change, no event

                // Calculate how much we can add
                int spaceAvailable = currentCapacity - totalSlots;
                int amountToAdd = Math.Min(quantity, spaceAvailable);

                if (amountToAdd <= 0)
                    return; // no-op: no space available

                int oldCount = currentCount;
                int newCount = currentCount + amountToAdd;
                _counts[itemId] = newCount;

                FireEvent(itemId, oldCount, newCount, reason);
            }
        }

        public bool TryRemove(ItemId itemId, int quantity, string reason = null)
        {
            if (itemId == null) throw new ArgumentNullException(nameof(itemId));
            if (quantity <= 0) return false; // no-op: non-positive quantity, no state change, no event

            lock (_lock)
            {
                int currentCount = GetCountUnsafe(itemId);

                if (currentCount < quantity)
                    return false; // no-op: insufficient funds, no state change, no event

                int oldCount = currentCount;
                int newCount = currentCount - quantity;

                if (newCount == 0)
                    _counts.Remove(itemId);
                else
                    _counts[itemId] = newCount;

                FireEvent(itemId, oldCount, newCount, reason);
                return true;
            }
        }

        private int GetCountUnsafe(ItemId itemId)
        {
            return _counts.TryGetValue(itemId, out var count) ? count : 0;
        }

        private void FireEvent(ItemId itemId, int oldQuantity, int newQuantity, string reason)
        {
            var evt = new InventoryChangedEvent(itemId, oldQuantity, newQuantity, reason);
            OnChanged?.Invoke(evt);
            _eventBus?.Publish(in evt);
        }
    }
}