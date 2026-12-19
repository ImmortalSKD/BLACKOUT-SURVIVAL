using Blackout.SaveLoad;
using Blackout.Power;
using Blackout.Shelter;

namespace Blackout.Missions
{
    public static class RelayStory
    {
        public static string Goal(int chapter) => chapter switch
        {
            0 => "Search the depot. Return home and rest until dawn.",
            1 => "Repair the bunk room at home.",
            2 => "Build the generator and start it from Power.",
            3 => "Find Ivo at the tram depot. Search it again.",
            4 => "Build a radio. Power it and answer the call in Log.",
            5 => "Search the sealed relay under Station Nine.",
            6 => "Choose who controls the restart in Log.",
            _ => "Keep the ward alive."
        };
        public static string Record(int index) => index switch
        {
            0 => "TRAM 08   /   A punch card stamped 06:14. The conductor finished the row by hand after the clocks stopped.",
            1 => "THE GROCER   /   A chalk ledger lists debts in minutes. One tin buys eight minutes on a hand pump.",
            2 => "YARD   /   A brass plate reads: TEST ISLAND. Behind it, someone scratched out the word TEST.",
            3 => "WARD C   /   Nila's recording: I counted the breaths between the sirens. Even the backup lights died on the same beat.",
            _ => "RELAY 09   /   The authority linked every grid to one emergency clock. A false fire report tripped every breaker. They saw the error and kept the lock in place. Only licensed wards were meant to restart."
        };
        public static void Progress(SavePayload s, PowerGrid grid)
        {
            if (s.chapter == 0 && (s.day > 1 || s.day == 1 && s.time >= 0.25f)) s.chapter++;
            if (s.chapter == 1 && s.Has(Room.Bunks)) s.chapter++;
            if (s.chapter == 2 && (s.running || grid.Lit(Circuit.Lights))) s.chapter++;
            if (s.chapter == 3 && s.crew > 0) s.chapter++;
            if (s.chapter == 4 && s.decided) s.chapter++;
            if (s.chapter == 5 && (s.clues & 16) != 0) s.chapter++;
            if (s.chapter == 6 && s.ending > 0) s.chapter++;
        }
        public static string Ending(SavePayload s) => s.ending == 1
            ? (s.shared ? "COMMON CURRENT   /   Nila reads the restart code aloud. Four roofs blink back. The school opens a night class."
                        : "OPEN LINE   /   You release the code. Only one roof answers. The clinic is silent.")
            : "THE GATE   /   You lock the switchboard. The ward keeps its light. At dawn Ivo finds a queue outside the fence.";
    }
}
