using System;
using Blackout.Resources;
using Blackout.Core;

namespace Blackout.Survival
{
    public readonly struct AtThresholdEvent
    {
        public readonly ResourceType ResourceType;
        public readonly int OldAmount, NewAmount;
        public readonly string Reason;
        public AtThresholdEvent(ResourceType type, int old, string reason)
        {
            ResourceType = type;
            OldAmount = old;
            NewAmount = 0;
            Reason = reason;
        }
    }

    public interface ISurvivalNeedsService
    {
        (int food, int fuel, int water) DailyConsumptionRates { get; }
        event Action<AtThresholdEvent> OnThresholdReached;
        void NeedsTick();
    }

    public sealed class SurvivalNeedsService : ISurvivalNeedsService, IDisposable
    {
        private readonly IResourceService stock;
        private readonly IEventBus bus;
        private readonly ITimeOfDayService clock;
        public (int food, int fuel, int water) DailyConsumptionRates { get; }
        public event Action<AtThresholdEvent> OnThresholdReached;
        public int ExtraMouths { get; set; }
        public SurvivalNeedsService(ITimeOfDayService clock, IResourceService stock, IEventBus bus,
            int food, int fuel, int water)
        {
            if (food < 0 || fuel < 0 || water < 0 || food > 100 || water > 100 || fuel > 100)
                throw new ArgumentOutOfRangeException(nameof(food));
            this.clock = clock;
            this.stock = stock;
            this.bus = bus;
            DailyConsumptionRates = (food, fuel, water);
            clock.OnDayChanged += DayChanged;
        }

        public void Dispose() => clock.OnDayChanged -= DayChanged;
        private void DayChanged(int day) => NeedsTick();
        public void NeedsTick()
        {
            var rates = DailyConsumptionRates;
            int extra = Math.Clamp(ExtraMouths, 0, 2);
            Consume(ResourceType.Food, rates.food + extra, "hunger");
            Consume(ResourceType.Water, rates.water + extra, "thirst");
            Consume(ResourceType.Fuel, rates.fuel, "warmth");
        }

        private void Consume(ResourceType type, int cost, string need)
        {
            if (cost == 0 || stock.TrySpend(type, cost, "daily " + need)) return;
            int old = stock.GetAmount(type);
            if (old > 0) stock.TrySpend(type, old, "last " + need);
            var evt = new AtThresholdEvent(type, old, need + " at zero");
            OnThresholdReached?.Invoke(evt);
            bus?.Publish(in evt);
        }
    }
}
