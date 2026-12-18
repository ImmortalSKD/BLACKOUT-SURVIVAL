using System;

namespace Blackout.Resources
{
    public readonly struct ResourceChangedEvent : IEquatable<ResourceChangedEvent>
    {
        public readonly ResourceType ResourceType;
        public readonly int OldAmount;
        public readonly int NewAmount;
        public readonly string Reason;

        public ResourceChangedEvent(ResourceType resourceType, int oldAmount, int newAmount, string reason = null)
        {
            ResourceType = resourceType;
            OldAmount = oldAmount;
            NewAmount = newAmount;
            Reason = reason;
        }

        public bool Equals(ResourceChangedEvent other)
        {
            return ResourceType == other.ResourceType
                && OldAmount == other.OldAmount
                && NewAmount == other.NewAmount
                && Reason == other.Reason;
        }

        public override bool Equals(object obj) => obj is ResourceChangedEvent other && Equals(other);

        public static bool operator ==(ResourceChangedEvent left, ResourceChangedEvent right) => left.Equals(right);

        public static bool operator !=(ResourceChangedEvent left, ResourceChangedEvent right) => !left.Equals(right);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = (int)ResourceType;
                hash = hash * 31 + OldAmount;
                hash = hash * 31 + NewAmount;
                if (Reason != null)
                    hash = hash * 31 + Reason.GetHashCode();
                return hash;
            }
        }

        public override string ToString()
        {
            return $"ResourceChangedEvent({ResourceType}: {OldAmount} → {NewAmount}, Reason: {Reason ?? "none"})";
        }
    }
}