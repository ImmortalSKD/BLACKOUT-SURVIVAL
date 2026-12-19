using System;
using Blackout.Core;
using Blackout.Power;
using Blackout.Resources;

namespace Blackout.World
{
    public interface IScavengeService
    {
        bool Collect(int site, LootTable table);
    }

    public sealed class ScavengeService : IScavengeService
    {
        private readonly Session run;
        public ScavengeService(Session run) => this.run = run;
        public bool Collect(int site, LootTable table)
        {
            var s = run.State;
            if (!table || site < 0 || site >= s.searches.Length || s.searches[site] >= 2 ||
                !float.IsFinite(table.timeCostSeconds) || table.timeCostSeconds < 0 || table.timeCostSeconds > 120) return false;
            if (site == 4 && s.chapter < 5) { run.Tell("Relay locked. Trace the radio call."); return false; }
            int index = s.searches[site] + s.day * 2;
            var loot = table.Roll(index);
            string report = "";
            int collected = 0;
            foreach (var (id,n) in loot)
            {
                if (!run.Pack.CanFit(id,n)) continue;
                run.Pack.Add(id,n,"scavenge");
                report += $"  +{n} {id.Value}";
                collected++;
            }
            if (collected == 0 && loot.Count > 0) { run.Tell("Pack full. Return home."); return false; }
            s.searches[site]++;
            s.clues |= 1 << site;
            if (site == 0 && s.chapter == 3)
            {
                run.Needs.ExtraMouths = s.crew = 1;
                s.trust = 50;
                report = "Ivo joined the watch. He knows a radio frequency.";
            }
            if (site == 3 && s.crew > 0 && !s.clinicHelp)
            {
                s.clinicHelp = true;
                s.morale = Math.Min(100,s.morale + 20);
                report += "  Found Ivo's sister's chart. +20 morale";
            }
            if (new Random(table.seed + index * 31).Next(100) <
                (run.Night && !run.Grid.Lit(Circuit.Lights) ? 55 : 8))
            {
                s.wounds = Math.Min(3,s.wounds + 1);
                run.Harm(6 + s.wounds * 2);
                report += "  /  Cut by glass";
            }
            run.Advance(table.timeCostSeconds);
            run.Tell(report.Length > 0 ? report : "Empty cache.");
            return true;
        }
    }
}
