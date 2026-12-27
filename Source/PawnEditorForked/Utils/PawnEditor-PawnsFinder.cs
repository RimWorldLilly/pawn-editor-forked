using RimWorld;
using System.Collections.Generic;
using Verse;

namespace PawnEditor
{
    internal static class PawnEditor_PawnsFinder
    {
        public static IEnumerable<Faction> GetAllFactionsContainingAtLeastOneHumanLike()
        {
            List<Faction> existingFactions = new List<Faction>();
            HashSet<Faction> seenFactions = new HashSet<Faction>();

            foreach (var pawn in PawnsFinder.All_AliveOrDead)
            {
                if (pawn.AnimalOrWildMan() && !pawn.IsWildMan())
                    continue;

                if (pawn.Faction != null)
                {
                    if (seenFactions.Add(pawn.Faction))
                        existingFactions.Add(pawn.Faction);
                }
                
            }
            return existingFactions;
        }

        public static List<Pawn> GetHumanPawnsWithoutFaction()
        {
            List<Pawn> pawnsWithoutFaction = new List<Pawn>();
            HashSet<Pawn> seenPawns = new HashSet<Pawn>();

            foreach (var pawn in PawnsFinder.All_AliveOrDead)
            {
                if (pawn.AnimalOrWildMan() && !pawn.IsWildMan())
                    continue;

                if ((pawn.Faction == null || pawn.Faction == default) && pawn.Faction != Find.FactionManager.ofPlayer)
                {

                    if (seenPawns.Add(pawn))
                        pawnsWithoutFaction.Add(pawn);
                }
            }

            return pawnsWithoutFaction;
        }
        
        public static List<Pawn> GetAllPawnsWithoutFaction()
        {
            List<Pawn> pawnsWithoutFaction = new List<Pawn>();
            HashSet<Pawn> seenPawns = new HashSet<Pawn>();

            foreach (var pawn in PawnsFinder.All_AliveOrDead)
            {
                if ((pawn.Faction == null || pawn.Faction == default) && pawn.Faction != Find.FactionManager.ofPlayer)
                {

                    if (seenPawns.Add(pawn))
                        pawnsWithoutFaction.Add(pawn);
                }
            }

            return pawnsWithoutFaction;
        }
    }
}
