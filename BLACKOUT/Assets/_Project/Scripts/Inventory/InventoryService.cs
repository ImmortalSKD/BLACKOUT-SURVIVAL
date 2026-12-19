using System;
using System.Collections.Generic;
using Blackout.Core;

namespace Blackout.Inventory
{
    // Capacity counts slots. Equal items always pack into full stacks followed by one partial stack.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class InventoryService : IInventoryService
    {
        private readonly Dictionary<ItemId, int> _counts = new();
        private readonly Dictionary<ItemId, int> _limits = new();
        private readonly IEventBus _eventBus;
        private readonly object _lock = new();
        private int _capacity, _used;

        public event Action<InventoryChangedEvent> OnChanged;
        public InventoryService(int initialCapacity = 100, IEventBus eventBus = null)
        {
            _eventBus = eventBus;
            SetCapacity(initialCapacity);
        }

        public int UsedSlots { get { lock (_lock) return _used; } }
        public int GetCapacity() { lock (_lock) return _capacity; }
        public void SetCapacity(int capacity)
        {
            lock (_lock)
            {
                if (capacity < _used) throw new ArgumentOutOfRangeException(nameof(capacity));
                _capacity = capacity;
            }
        }

        public void Define(ItemId id, int stack)
        {
            Check(id);
            lock (_lock)
            {
                if (stack < 1) throw new ArgumentOutOfRangeException(nameof(stack));
                if (_counts.ContainsKey(id)) throw new InvalidOperationException("Item already in use");
                _limits[id] = stack;
            }
        }

        private static void Check(ItemId id)
        {
            if (string.IsNullOrWhiteSpace(id.Value)) throw new ArgumentException("Invalid item id");
        }
        private int Limit(ItemId id) => _limits.TryGetValue(id, out var n) ? n : 1;
        private int Slots(ItemId id, int count) => count == 0 ? 0 : 1 + (count - 1) / Limit(id);
        public int GetCount(ItemId id)
        {
            Check(id);
            lock (_lock) return _counts.TryGetValue(id, out var n) ? n : 0;
        }
        public int StackSize(ItemId id, int index)
        {
            lock (_lock)
            {
                int n = GetCount(id);
                if (index < 0 || index >= Slots(id, n)) return 0;
                return Math.Min(Limit(id), n - index * Limit(id));
            }
        }

        public bool CanAfford(ItemId id, int quantity) => quantity >= 0 && GetCount(id) >= quantity;
        public bool CanFit(ItemId id, int quantity)
        {
            lock (_lock)
            {
                int old = GetCount(id);
                return quantity > 0 && quantity <= int.MaxValue - old &&
                    Slots(id, old + quantity) - Slots(id, old) <= _capacity - _used;
            }
        }

        private InventoryChangedEvent Set(ItemId id, int count, string reason)
        {
            int old = GetCount(id);
            _used += Slots(id, count) - Slots(id, old);
            if (count == 0) _counts.Remove(id);
            else _counts[id] = count;
            return new InventoryChangedEvent(id, old, count, reason);
        }

        public void Add(ItemId id, int quantity, string reason = null)
        {
            InventoryChangedEvent change;
            lock (_lock)
            {
                if (!CanFit(id, quantity)) return;
                change = Set(id, GetCount(id) + quantity, reason);
            }
            FireEvent(change);
        }
        public bool TryRemove(ItemId id, int quantity, string reason = null)
        {
            InventoryChangedEvent change;
            lock (_lock)
            {
                if (quantity <= 0 || !CanAfford(id, quantity)) return false;
                change = Set(id, GetCount(id) - quantity, reason);
            }
            FireEvent(change);
            return true;
        }

        // Serialize paired locks so opposite transfers cannot deadlock. Notify after both mutations.
        private static readonly object Transfers = new();
        public bool TransferTo(InventoryService other, ItemId id, int quantity)
        {
            if (other == null || other == this || quantity <= 0) return false;
            InventoryChangedEvent loss, gain;
            lock (Transfers)
            lock (_lock)
            lock (other._lock)
            {
                if (!CanAfford(id, quantity) || !other.CanFit(id, quantity)) return false;
                loss = Set(id, GetCount(id) - quantity, "transfer");
                gain = other.Set(id, other.GetCount(id) + quantity, "transfer");
            }
            FireEvent(loss);
            other.FireEvent(gain);
            return true;
        }

        private void FireEvent(InventoryChangedEvent evt)
        {
            OnChanged?.Invoke(evt);
            _eventBus?.Publish(in evt);
        }
    }
}
