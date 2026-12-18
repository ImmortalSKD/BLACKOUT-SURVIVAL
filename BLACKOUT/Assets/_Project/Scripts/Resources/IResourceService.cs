using System;

namespace Blackout.Resources
{
    public interface IResourceService
    {
        int GetAmount(ResourceType type);
        int GetCap(ResourceType type);
        void SetCap(ResourceType type, int cap);
        bool CanAfford(ResourceType type, int amount);

        /// <summary>
        /// Adds resources, clamped to the current cap (never exceeds it, never negative).
        /// Contract: amount &lt;= 0 is a no-op, and an Add when already at cap is a no-op.
        /// In every no-op case state is unchanged and no event is raised on any channel.
        /// A state-changing Add raises exactly one ResourceChangedEvent (see OnChanged).
        /// </summary>
        void Add(ResourceType type, int amount, string reason = null);

        /// <summary>
        /// Spends resources atomically. Contract: amount &lt;= 0 or insufficient funds
        /// returns false with no state change and no event on any channel. A successful
        /// spend raises exactly one ResourceChangedEvent (see OnChanged).
        /// </summary>
        bool TrySpend(ResourceType type, int amount, string reason = null);

        /// <summary>
        /// Notification contract — one event per successful mutation, two delivery channels:
        ///   1. this C# event (the interface-contract path for UI/audio subscribers);
        ///   2. IEventBus.Publish (the GAME_ARCHITECTURE.md §4 path), only when an
        ///      IEventBus was supplied at construction.
        /// Both channels fire for the same mutation, so a subscriber must listen on
        /// exactly one channel or every change arrives twice. Failed/no-op calls
        /// (Add with amount &lt;= 0, Add at cap, rejected TrySpend) raise nothing
        /// on either channel.
        /// </summary>
        event Action<ResourceChangedEvent> OnChanged;
    }
}