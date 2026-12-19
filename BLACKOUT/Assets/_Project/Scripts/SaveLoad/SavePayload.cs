using System;
using Blackout.Core;
using Blackout.Resources;
using Blackout.Shelter;

namespace Blackout.SaveLoad
{
    // Detached DTO. No live services are changed until the entire document has passed validation.
    [Serializable]
    public sealed class SavePayload
    {
        public int v = 1, day;
        public float time = 16f / 24, x, z;
        public int[] stock = new int[(int)ResourceType.Count];
        public int[] pack = new int[(int)ResourceType.Count];
        public int[] searches = new int[5];
        public int health = 100, hunger, thirst, fatigue, wounds, morale = 60;
        public int rooms, battery, priority, output, chargeHours, wear, crew, role, trust, clues, chapter, ending;
        public bool running, shared, decided, clinicHelp;
        public bool industrial;
        public int works;
        public bool Has(Room room) => (rooms & (int)room) != 0;
        public int Capacity => Has(Room.Lockers) ? 60 : 24;

        public bool Valid(SurvivalTuning tuning)
        {
            if (v != 1 || day < 0 || day > 1000000 || !float.IsFinite(time) || time < 0 || time >= 1 ||
                !float.IsFinite(x) || !float.IsFinite(z) || Math.Abs(x) > 31 || Math.Abs(z) > 31 ||
                stock?.Length != (int)ResourceType.Count || pack?.Length != stock.Length ||
                searches?.Length != 5 || tuning.items.Length != stock.Length) return false;
            long used = 0;
            for (int i = 0; i < stock.Length; i++)
            {
                if (stock[i] < 0 || stock[i] > Capacity || pack[i] < 0 || pack[i] > 10000) return false;
                if (pack[i] > 0) used += 1 + (pack[i] - 1) / tuning.items[i].MaxStack;
            }
            foreach (int n in searches) if (n < 0 || n > 2) return false;
            foreach (int n in new[] {health,hunger,thirst,fatigue,morale,trust,wear})
                if (n < 0 || n > 100) return false;
            return works >= 0 && works < 32 && (chapter == 7 || (!industrial && works == 0)) &&
                ((works & 4) == 0 || (works & 3) == 3) && ((works & 8) == 0 || (works & 4) != 0) &&
                ((works & 16) == 0 || (works & 8) != 0) && used <= tuning.packSlots && health > 0 && wounds >= 0 && wounds <= 3 &&
                rooms >= 0 && rooms < 128 && battery >= 0 && battery <= 6 && priority >= 0 && priority < 4 &&
                output >= 0 && output < 16 && chargeHours >= 0 && chargeHours <= 1 &&
                crew >= 0 && crew <= 2 && role >= 0 && role < 3 && clues >= 0 && clues < 32 &&
                chapter >= 0 && chapter <= 7 && ending >= 0 && ending <= 2 &&
                (!running || Has(Room.Generator)) && (chapter < 2 || Has(Room.Bunks)) &&
                (chapter < 3 || Has(Room.Generator)) && (chapter < 4 || crew > 0) &&
                (chapter < 5 || (decided && Has(Room.Radio))) && (ending == 0) == (chapter < 7);
        }
    }
}
