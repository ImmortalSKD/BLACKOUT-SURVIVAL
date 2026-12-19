using System;
using Blackout.Core;

namespace Blackout.Inventory
{
    /// <summary>
    /// Immutable event struct published on inventory mutations.
    /// Single notification funnel via IEventBus following ResourceService pattern.
    /// </summary>
    public readonly struct InventoryChangedEvent : IEquatable<InventoryChangedEvent>
    {
        public ItemId ItemId { get; }
        public int OldQuantity { get; }
        public int NewQuantity { get; }
        public string Reason { get; }

        public InventoryChangedEvent(ItemId itemId, int oldQuantity, int newQuantity, string reason = null)
        {
            ItemId = itemId;
            OldQuantity = oldQuantity;
            NewQuantity = newQuantity;
            Reason = reason;
        }

        public bool Equals(InventoryChangedEvent other)
        {
            return ItemId.Equals(other.ItemId)
                && OldQuantity == other.OldQuantity
                && NewQuantity == other.NewQuantity
                && Reason == other.Reason;
        }

        public override bool Equals(object obj) => obj is InventoryChangedEvent other && Equals(other);
        public static bool operator ==(InventoryChangedEvent left, InventoryChangedEvent right) => left.Equals(right);
        public static bool operator !=(InventoryChangedEvent left, InventoryChangedEvent right) => !left.Equals(right);

        public override int GetHashCode()
        {
            int hash = ItemId.GetHashCode();
            hash = hash * 31 + OldQuantity;
            hash = hash * 31 + NewQuantity;
            if (Reason != null) hash = hash * 31 + Reason.GetHashCode();
            return hash;
        }

        public override string ToString()
        {
            return $"InventoryChangedEvent({ItemId}: {OldQuantity} → {NewQuantity}, Reason: {Reason ?? "none"})";
        }
    }
}