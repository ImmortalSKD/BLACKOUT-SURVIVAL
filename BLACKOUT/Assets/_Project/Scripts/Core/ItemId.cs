using System;
using UnityEngine;

namespace Blackout.Core
{
    /// <summary>
    /// Immutable identifier for an ItemDefinition.
    /// Immutable struct ensures consistency in events and collections.
    /// Serializable for Unity's serialization system.
    /// </summary>
    [Serializable]
    public readonly struct ItemId : IEquatable<ItemId>
    {
        [SerializeField] private readonly string _value;

        public string Value => _value;

        public ItemId(string value)
        {
            _value = value ?? throw new ArgumentNullException(nameof(value));
        }

        public bool Equals(ItemId other) => string.Equals(_value, other._value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is ItemId other && Equals(other);
        public override int GetHashCode() => _value != null ? _value.GetHashCode() : 0;
        public static bool operator ==(ItemId left, ItemId right) => left.Equals(right);
        public static bool operator !=(ItemId left, ItemId right) => !left.Equals(right);
        public override string ToString() => $"ItemId({_value})";
    }
}
