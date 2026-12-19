using Blackout.Resources;
using Blackout.SaveLoad;

namespace Blackout.World
{
    // The canal turbine is independent of the fuel generator at home.
    public static class Pumpworks
    {
        public static bool Powered(SavePayload s) => (s.works & 4) != 0;
        public static bool Pumping(SavePayload s) => (s.works & 8) != 0;
        public static bool Done(SavePayload s,int site) => (s.works & (1 << site)) != 0;

        public static string Goal(SavePayload s)
        {
            if (!Done(s,0)) return "Recover the isolator from Foundry Six.";
            if (!Done(s,1)) return "Open the sluice at the intake.";
            if (!Powered(s)) return "Fit the isolator and turn the turbine.";
            if (!Pumping(s)) return "Reconnect the pumps at the water tower.";
            if (!Done(s,4)) return "Pumps online. Optional task • search the locker.";
            return "Canal line restored. Return to Relay Ward via Routes.";
        }
        public static bool Visit(Session run,int site)
        {
            var state = run.State;
            if (!state.industrial || state.chapter != 7 || site < 0 || site > 4 || Done(state,site)) return false;
            if (site == 2 && (state.works & 3)!=3 || site == 3 && !Powered(state))
            {
                run.Tell(Goal(state));
                return false;
            }
            if (site == 4 && !Pumping(state))
            {
                run.Tell("The locker is under water. Get the pumps working first.");
                return false;
            }
            if (site == 4 && !run.Pack.CanFit(run.Config.items[4].Id,3))
            {
                run.Tell("Make room for three electronic components first.");
                return false;
            }
            if (site == 1 && run.Night)
            {
                run.Harm(6);
                state.wounds = System.Math.Min(3,state.wounds+1);
            }
            state.works |= 1 << site;
            if (site == 4) run.Pack.Add(run.Config.items[4].Id,3,"canal locker");
            run.Advance(run.Clock.DayLengthSeconds/48f);
            run.Tell(site switch
            {
                0 => "Ivo • This isolator kept the night shift alive. We can use it again.",
                1 => "The sluice opens. The turbine pit fills with river water.",
                2 => "The canal line is live. The water tower still needs a connection.",
                3 => "Clean water reaches the ward. Two extra units arrive each dawn.",
                _ => state.shared ? "Nila • They delivered filters by boat. I know this handwriting.   +3 electronics"
                                  : "A wet manifest lists filters sent to the silent clinic.   +3 electronics"
            });
            return true;
        }
    }
}
