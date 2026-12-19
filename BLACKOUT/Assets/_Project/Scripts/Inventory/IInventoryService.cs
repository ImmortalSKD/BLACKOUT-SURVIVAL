using System;
using Blackout.Core;
using UnityEngine;

namespace Blackout.Inventory
{
    public interface IInventoryService
    {
        int GetCount(ItemId itemId);
        int GetCapacity();
        int UsedSlots { get; }
        bool CanFit(ItemId id, int quantity);
        int StackSize(ItemId id, int index);
        void SetCapacity(int capacity);

        bool CanAfford(ItemId itemId, int quantity);

        /// <summary>
        /// Adds items, merging with existing stacks where possible.
        /// Contract: quantity <= 0 is a no-op, and an Add at capacity is a no-op.
        /// Non-positive quantity = no state change, no event on any channel.
        /// A successful mutation raises exactly one InventoryChangedEvent.
        /// </summary>
        void Add(ItemId itemId, int quantity, string reason = null);

        /// <summary>
        /// Removes items from the inventory.
        /// Contract: quantity <= 0 or insufficient funds returns false with no state change.
        /// A successful remove raises exactly one InventoryChangedEvent.
        /// </summary>
        bool TryRemove(ItemId itemId, int quantity, string reason = null);

        /// <summary>
        /// Notification contract — event fires for every successful mutation.
        /// Subscribers should listen on exactly one channel to avoid duplicates.
        /// Failed/no-op calls raise nothing.
        /// </summary>
        event Action<InventoryChangedEvent> OnChanged;
    }
}
