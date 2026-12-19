using System;
using Blackout.Resources;
using Blackout.SaveLoad;
using Blackout.Shelter;

namespace Blackout.Power
{
    public enum Circuit { Lights, Radio, Clinic, Workshop }
    public sealed class PowerGrid
    {
        private readonly SavePayload state;
        private readonly IResourceService stock;
        public PowerGrid(SavePayload state, IResourceService stock)
        {
            this.state = state;
            this.stock = stock;
        }
        public bool Lit(Circuit c) => (state.output & (1 << (int)c)) != 0;
        public static int Draw(int i) => i == 0 ? 1 : 2;
        public bool Connected(int i) => i switch
        {
            0 => state.Has(Room.Generator), 1 => state.Has(Room.Radio),
            2 => state.Has(Room.Clinic), 3 => state.Has(Room.Workshop), _ => false
        };

        public bool Start()
        {
            if (state.running || !state.Has(Room.Generator) || state.wear >= 100 || !Fuel()) return false;
            state.running = true;
            return true;
        }

        private bool Fuel()
        {
            if (state.chargeHours > 0) { state.chargeHours--; return true; }
            if (!stock.TrySpend(ResourceType.Fuel,1,"generator")) return false;
            state.chargeHours = 1;
            return true;
        }

        // Starting pays for the current interval. Subsequent hourly boundaries settle the next one.
        public void Dispatch(bool starting = false)
        {
            if (state.running && !starting && (state.wear >= 100 || !Fuel())) state.running = false;
            int available = state.battery + (state.running ? 3 : 0);
            if (state.running) state.wear = Math.Min(100,state.wear + 2);
            state.output = 0;
            for (int n = 0; n < 4; n++)
            {
                int i = (n + state.priority) % 4;
                if (!Connected(i) || Draw(i) > available) continue;
                available -= Draw(i);
                state.output |= 1 << i;
            }
            state.battery = Math.Min(6, available);
        }
    }
}
