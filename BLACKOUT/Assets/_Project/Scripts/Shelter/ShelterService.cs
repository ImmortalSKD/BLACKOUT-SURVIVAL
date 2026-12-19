using Blackout.Resources;
using Blackout.SaveLoad;

namespace Blackout.Shelter
{
    public enum Room { Bunks = 1, Generator = 2, Radio = 4, Workshop = 8, Clinic = 16, Wall = 32, Lockers = 64 }

    public sealed class ShelterService
    {
        private readonly SavePayload state;
        private readonly IResourceService stock;
        public ShelterService(SavePayload state, IResourceService stock)
        {
            this.state = state;
            this.stock = stock;
        }

        public static (int metal, int parts) Cost(Room room) => room switch
        {
            Room.Bunks => (3,0), Room.Generator => (4,2), Room.Radio => (2,2),
            Room.Clinic => (3,1), Room.Workshop => (3,2), Room.Wall => (4,0),
            Room.Lockers => (2,0), _ => throw new System.ArgumentException()
        };

        public bool Build(Room room)
        {
            var (metal,parts) = Cost(room);
            if (state.Has(room) || (room != Room.Bunks && !state.Has(Room.Bunks)) ||
                !stock.CanAfford(ResourceType.Scrap,metal) || !stock.CanAfford(ResourceType.Components,parts)) return false;
            stock.TrySpend(ResourceType.Scrap,metal,"build");
            if (parts > 0) stock.TrySpend(ResourceType.Components,parts,"build");
            state.rooms |= (int)room;
            if (room == Room.Lockers)
                for (int i = 0; i < (int)ResourceType.Count; i++) stock.SetCap((ResourceType)i, state.Capacity);
            return true;
        }

        public bool Repair()
        {
            if (state.wear == 0 || !stock.TrySpend(ResourceType.Scrap,2,"repairs")) return false;
            state.wear = 0;
            return true;
        }
    }
}
