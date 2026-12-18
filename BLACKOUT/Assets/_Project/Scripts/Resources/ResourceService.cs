using System;
using Blackout.Core;

namespace Blackout.Resources
{
    public sealed class ResourceService : IResourceService
    {
        private readonly int[] _amounts;
        private readonly int[] _caps;
        private readonly IEventBus _eventBus;
        private readonly object _lock = new();

        public event Action<ResourceChangedEvent> OnChanged;

        public ResourceService(IEventBus eventBus = null)
        {
            _eventBus = eventBus;
            int count = (int)ResourceType.Count;
            _amounts = new int[count];
            _caps = new int[count];

            for (int i = 0; i < count; i++)
            {
                _amounts[i] = 0;
                _caps[i] = int.MaxValue;
            }
        }

        public int GetAmount(ResourceType type)
        {
            ValidateType(type);
            lock (_lock)
            {
                return _amounts[(int)type];
            }
        }

        public int GetCap(ResourceType type)
        {
            ValidateType(type);
            lock (_lock)
            {
                return _caps[(int)type];
            }
        }

        public void SetCap(ResourceType type, int cap)
        {
            ValidateType(type);
            if (cap < 0)
                throw new ArgumentOutOfRangeException(nameof(cap), "Resource cap cannot be negative.");

            lock (_lock)
            {
                int idx = (int)type;
                _caps[idx] = cap;
                if (_amounts[idx] > cap)
                {
                    int oldAmount = _amounts[idx];
                    _amounts[idx] = cap;
                    FireEvent(type, oldAmount, cap, "CapApplied");
                }
            }
        }

        public bool CanAfford(ResourceType type, int amount)
        {
            ValidateType(type);
            if (amount < 0)
                return false;
            if (amount == 0)
                return true;

            lock (_lock)
            {
                return _amounts[(int)type] >= amount;
            }
        }

        /// <summary>
        /// At-cap Add is a documented no-op (see IResourceService.Add): when
        /// min(current + amount, cap) equals current, nothing is mutated and no
        /// event is raised on any channel. Rationale: cap-full is a normal steady
        /// state, not an error — clamping forever would fire an event on every
        /// excess Add and cause duplicate/meaningless notifications.
        /// </summary>
        public void Add(ResourceType type, int amount, string reason = null)
        {
            ValidateType(type);
            if (amount <= 0)
                return; // documented no-op: non-positive amount, no state change, no event on any channel

            lock (_lock)
            {
                int idx = (int)type;
                int current = _amounts[idx];
                int cap = _caps[idx];

                // Clamp target = min(current + amount, cap); long guard prevents
                // int overflow before the cap comparison.
                long potential = (long)current + amount;
                int target = (int)(potential > cap ? cap : (potential > int.MaxValue ? int.MaxValue : potential));

                if (target == current)
                    return; // documented no-op: already at cap, no state change, no event on any channel

                int oldAmount = current;
                _amounts[idx] = target;
                FireEvent(type, oldAmount, target, reason);
            }
        }

        public bool TrySpend(ResourceType type, int amount, string reason = null)
        {
            ValidateType(type);
            if (amount <= 0)
                return false; // non-positive spend rejected with no state change, no event

            lock (_lock)
            {
                int idx = (int)type;
                int current = _amounts[idx];

                if (current < amount)
                    return false; // insufficient funds, no state change, no event

                int oldAmount = current;
                int newAmount = current - amount;
                _amounts[idx] = newAmount;
                FireEvent(type, oldAmount, newAmount, reason);
                return true;
            }
        }

        /// <summary>
        /// Single notification point: called exactly once per successful mutation,
        /// inside the lock. Delivers the same immutable event on both documented
        /// channels — the C# OnChanged event (interface contract path) and
        /// IEventBus (architecture §4 path, when a bus was supplied). No-op and
        /// failed calls never reach this method, so neither channel ever receives
        /// duplicate or spurious events; subscribers must listen on one channel
        /// only (see IResourceService.OnChanged).
        /// </summary>
        private void FireEvent(ResourceType type, int oldAmount, int newAmount, string reason)
        {
            var evt = new ResourceChangedEvent(type, oldAmount, newAmount, reason);
            OnChanged?.Invoke(evt);
            _eventBus?.Publish(in evt);
        }

        private static void ValidateType(ResourceType type)
        {
            if (type < ResourceType.Fuel || type >= ResourceType.Count)
                throw new ArgumentOutOfRangeException(nameof(type), $"Invalid ResourceType: {type}");
        }
    }
}