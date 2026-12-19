using System;
using Blackout.Core;
using Blackout.Inventory;
using Blackout.Resources;
using Blackout.SaveLoad;
using Blackout.Power;
using Blackout.Survival;
using Blackout.Survivors;
using Blackout.Shelter;
using Blackout.Missions;
using R = Blackout.Resources.ResourceType;

namespace Blackout.World
{
    public sealed class Session : IDisposable
    {
        public readonly SurvivalTuning Config;
        public readonly SavePayload State;
        public readonly TimeOfDayService Clock = new();
        public readonly IResourceService Stock;
        public readonly InventoryService Pack;
        public readonly PowerGrid Grid;
        public readonly ShelterService Base;
        public readonly SurvivalNeedsService Needs;
        public readonly ScavengeService Search;
        public int Hour => (int)(Clock.TimeOfDay01 * 24);
        public bool Night => Hour < 6 || Hour >= 19;
        public string Message { get; private set; }
        public int Revision { get; private set; }
        public event Action<string> Notice;
        public Session(SurvivalTuning config, IEventBus bus, SavePayload saved = null)
        {
            Config = config;
            State = saved ?? new SavePayload { stock = new[] { 3, 2, 4, 1, 0, 4, 1 } };
            if (!State.Valid(config)) throw new ArgumentException("Bad snapshot");
            Clock.SetDayLength(config.daySeconds);
            Clock.Restore(State.day, State.time);
            Stock = new ResourceService(bus);
            Pack = new InventoryService(config.packSlots, bus);
            for (int i = 0; i < (int)R.Count; i++)
            {
                Stock.SetCap((R)i, State.Capacity);
                Stock.Add((R)i, State.stock[i], "load");
                var item = config.items[i];
                Pack.Define(item.Id, item.MaxStack);
                Pack.Add(item.Id, State.pack[i], "load");
            }
            Needs = new SurvivalNeedsService(Clock,Stock,bus,config.dailyFoodConsumption,
                config.dailyFuelConsumption,config.dailyWaterConsumption) { ExtraMouths = State.crew };
            Needs.OnThresholdReached += Shortage;
            Grid = new PowerGrid(State,Stock);
            Base = new ShelterService(State,Stock);
            Search = new ScavengeService(this);
            Message = saved == null ? "Mara, tap a site to search. Bring the haul home." : "Back on duty.";
        }

        public void Dispose()
        {
            Needs.OnThresholdReached -= Shortage;
            Needs.Dispose();
        }

        public void Tell(string message)
        {
            RelayStory.Progress(State, Grid);
            Message = message;
            Revision++;
            Notice?.Invoke(message);
        }

        public SavePayload Snapshot()
        {
            for (int i = 0; i < (int)R.Count; i++)
            {
                State.stock[i] = Stock.GetAmount((R)i);
                State.pack[i] = Pack.GetCount(Config.items[i].Id);
            }
            return State;
        }

        public void Advance(float seconds)
        {
            if (Clock.IsPaused || !float.IsFinite(seconds) || seconds <= 0 || seconds > Clock.DayLengthSeconds * 30) return;
            while (seconds > 0)
            {
                int hour = Hour;
                float step = Math.Min(seconds, Clock.DayLengthSeconds / 32f);
                Clock.AdvanceTime(step);
                seconds -= step;
                State.day = Clock.Day;
                State.time = Clock.TimeOfDay01;
                if (Hour != hour) OnHour();
            }
        }

        private void Shortage(AtThresholdEvent e)
        {
            if (e.ResourceType == R.Food) State.hunger = Math.Min(100, State.hunger + 50);
            if (e.ResourceType == R.Water) State.thirst = Math.Min(100, State.thirst + 50);
            Harm(9);
            Tell("Ration shortfall. " + e.Reason);
        }

        public void Harm(int injury)
        {
            State.health -= injury;
            if (State.health > 0) return;
            State.health = 40;
            State.fatigue = State.hunger = State.thirst = State.wounds = 0;
            foreach (var item in Config.items) Pack.TryRemove(item.Id, Pack.GetCount(item.Id), "rescue");
            Tell("A ferry crew pulled you out. Your pack was lost.");
        }

        private void OnHour()
        {
            bool running = State.running;
            Grid.Dispatch();
            if (running && !State.running) Tell("Generator offline. Check fuel and wear.");
            State.fatigue = Math.Min(100, State.fatigue + 2);
            if (State.fatigue >= 90 || State.hunger > 0 || State.thirst > 0) Harm(1);
            if (Grid.Lit(Circuit.Clinic)) State.health = Math.Min(100, State.health + 3);
            if (Grid.Lit(Circuit.Workshop) && Hour % 3 == 0) Stock.Add(R.Components,1,"workshop");
            Crew.Shift(State,Stock,Grid,Hour);
            if (Hour == 22)
            {
                int guard = (State.Has(Room.Wall) ? 2 : 0) + (Grid.Lit(Circuit.Lights) ? 1 : 0)
                    + (State.role == 0 && State.morale >= 20 ? State.crew : 0);
                if (guard < 2 && Stock.TrySpend(R.Ammunition,1,"warning shot")) guard++;
                if (guard < 2)
                {
                    Stock.TrySpend(R.Food,1,"raiders");
                    Harm(8);
                    Tell("Raid at the fence. Build a wall or assign watch.");
                }
                else Tell("The gate held. No losses.");
            }
            if (Hour == 6)
            {
                Array.Clear(State.searches,0,State.searches.Length);
                if (Pumpworks.Pumping(State)) Stock.Add(R.Water,2,"canal pumps");
                Tell("Dawn. New caches are accessible.");
            }
            RelayStory.Progress(State,Grid);
            Revision++;
        }

        public void Deposit()
        {
            int moved = 0;
            for (int i = 0; i < Config.items.Length; i++)
            {
                var id = Config.items[i].Id;
                int n = Math.Min(Pack.GetCount(id), Stock.GetCap((R)i) - Stock.GetAmount((R)i));
                if (n > 0 && Pack.TryRemove(id,n,"unpack"))
                {
                    Stock.Add((R)i,n,"unpack");
                    moved += n;
                }
            }
            Tell(moved == 0 ? "At home. Open Shelter to build or rest." : $"Stored {moved} supplies. Shelter is ready.");
        }
        public void Rest()
        {
            float hours = 6 - Clock.TimeOfDay01 * 24;
            if (hours < 0.02f) hours += 24;
            Advance((hours + 0.01f) * Clock.DayLengthSeconds / 24);
            State.fatigue = 0;
            State.health = Math.Min(100,State.health + (State.Has(Room.Bunks) ? 22 : 5));
            Tell("Dawn. Sites refreshed. " + (State.hunger + State.thirst > 0 ? "Rations needed!" : "Check your stores."));
        }
        public void Treat()
        {
            if ((State.health < 100 || State.wounds > 0) && Stock.TrySpend(R.Medicine,1,"first aid"))
            {
                State.health = Math.Min(100,State.health + 35);
                State.wounds = 0;
                Tell("Wounds dressed.");
            }
            else Tell("No treatment needed or no medicine.");
        }
        public void Eat()
        {
            if (!Stock.CanAfford(R.Food,1) || !Stock.CanAfford(R.Water,1)) { Tell("Need food and water."); return; }
            Stock.TrySpend(R.Food,1,"meal");
            Stock.TrySpend(R.Water,1,"meal");
            State.hunger = State.thirst = 0;
            State.fatigue = Math.Max(0,State.fatigue - 25);
            Tell("Fed and hydrated.");
        }
        public void SwitchPower()
        {
            if (State.running) { State.running = false; Tell("Stopped. Circuits hold until the hour."); return; }
            if (State.output != 0 && State.battery > 0 && State.chargeHours == 1)
            {
                State.running = true;
                Tell("Resumed. Current allocation held.");
                return;
            }
            if (!Grid.Start()) { Tell("Check generator, fuel and wear."); return; }
            Grid.Dispatch(true);
            Tell("Line live. Route priority on the board.");
        }

        public void Answer(bool share)
        {
            if (State.chapter != 4 || !Grid.Lit(Circuit.Radio)) { Tell("Power the radio first."); return; }
            if (share && !Stock.TrySpend(R.Fuel,2,"clinic convoy")) { Tell("The ambulance needs 2 fuel."); return; }
            State.decided = true;
            State.shared = share;
            State.trust = share ? 90 : 20;
            if (share) Needs.ExtraMouths = State.crew = 2;
            Tell(share ? "Nila joined. Her recorder points to Relay 09." : "Ivo traced the call to Relay 09.");
        }

        public void Finish(int ending)
        {
            if (State.chapter != 6 || ending < 1 || ending > 2) return;
            State.ending = ending;
            Tell(RelayStory.Ending(State));
        }
    }
}
