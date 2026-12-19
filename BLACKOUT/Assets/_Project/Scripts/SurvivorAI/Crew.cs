using System;
using Blackout.SaveLoad;
using Blackout.Resources;
using Blackout.Power;

namespace Blackout.Survivors
{
    public static class Crew
    {
        public static string Duty(int role) => role == 0 ? "Watch" : role == 1 ? "Salvage" : "Care";
        public static void Shift(SavePayload s, IResourceService stock, PowerGrid grid, int hour)
        {
            if (s.crew == 0 || hour % 6 != 0) return;
            bool hungry = s.hunger >= 40 || s.thirst >= 40;
            s.morale = Math.Clamp(s.morale + (hungry ? -8 : grid.Lit(Circuit.Lights) ? 4 : 1), 0, 100);
            if (hungry || s.morale < 20 || hour == 0) return;
            if (s.role == 1) stock.Add(ResourceType.Scrap, s.crew, "Ivo's shift");
            if (s.role == 2) s.health = Math.Min(100, s.health + 2 * s.crew);
        }
    }
}
