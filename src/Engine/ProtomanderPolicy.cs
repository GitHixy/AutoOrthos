using System;
using AutoPalace.Game;

namespace AutoPalace.Engine;

/// <summary>
/// Which protomander to use right now, if any, in Eureka Orthos. Big pulls and emergencies first, then cures, then
/// the boss and danger buffs, then the floor-start routine. The same shape as the Palace's rules, with Orthos's own
/// three in place of Rage, Lust and Resolution: Storms (every monster on the floor down to a few HP), Lethargy (every
/// monster on the floor but a boss attacks every 9 s instead of 3) and Dread (the dreadnaught, whose Rotosmash kills most monsters in a
/// hit, and does nothing under Knockback Penalty).
/// </summary>
public static class ProtomanderPolicy
{
    /// <summary>Pylon progress (open at 11) up to which enough kills are left for a spare Dread to be worth it.</summary>
    private const int SpareDreadUntil = 5;

    /// <summary>Monsters in reach for a spare Dread to be worth it.</summary>
    private const int SpareDreadMonsters = 3;

    /// <summary>HP share under which a single monster is worth a Storms or a Dread: above it, Steel and potions are enough.</summary>
    private const float LoneMonsterHp = 0.4f;

    public static (Pomander Pomander, string Why)? Decide(PomanderContext c)
    {
        var p = c.Palace;
        var cfg = c.Config;
        if (!cfg.AutoPomanders) return null;
        if (c.Transfigured) return null;

        bool Has(Pomander x) => p.Count(x) > 0;
        bool Fresh(Pomander x) => Has(x) && !c.UsedThisFloor.Contains(x);
        var title = c.Kind == RunKind.Title;

        // No items: Serenity is the only way out, a whole floor without potions can kill. Up to 20 the last one is kept.
        if (c.ItemPenalty)
            return cfg.PomanderSerenity && !c.InCombat && Fresh(Pomander.Serenity) && (p.Floor > 20 || p.Count(Pomander.Serenity) >= 2)
                ? (Pomander.Serenity, "No items on this floor") : null;
        var dreadWorks = !c.KnockbackPenalty;
        // Steel and Strength carry over floors: a new one while the last has more than two minutes left wastes it.
        bool Lasts(Pomander x) => x switch
        {
            Pomander.Steel => c.SteelLeft > 120,
            Pomander.Strength => c.StrengthLeft > 120,
            _ => false,
        };
        // Witching for each new pack, never two on the same one.
        bool WitchingReady() => Has(Pomander.Witching)
                                && (!c.UsedThisFloor.Contains(Pomander.Witching)
                                    || (c.SinceWitching > TimeSpan.FromSeconds(25) && c.FreshAggro >= 2));
        // The last Steel and Strength of a set belong to its boss.
        var hardSet = title && !p.IsBossFloor && p.Floor % 10 >= 6;
        bool Spare(Pomander x) => Fresh(x) && (!hardSet || x is not (Pomander.Steel or Pomander.Strength) || p.Count(x) > 1);

        // ------------------------------------------------------------ big pulls
        var bigPull = c.DeadlyThree || (c.TankPacks ? c.Aggro >= 5 || (c.Aggro >= 4 && c.HpRatio < 0.5f) || (c.Aggro >= 3 && c.HpRatio < 0.4f) : c.Aggro >= 3);
        // One answer per pack: right after a Witching or a Storms, what's on us is harmless or nearly dead.
        var handled = c.SinceWitching < TimeSpan.FromSeconds(25) || c.SinceStorms < TimeSpan.FromSeconds(15);
        // A spare Storms on a crowd saves the Witching, and the kills open the Pylon. The last one stays for a Dread Beast.
        if (cfg.PomanderEmergency && c.InCombat && bigPull && c.Aggro >= 4 && !handled && !p.IsBossFloor
            && p.Floor >= 31 && p.Count(Pomander.Storms) >= 2 && Fresh(Pomander.Storms))
            return (Pomander.Storms, $"{c.Aggro} enemies on us: a spare Storms");
        if (cfg.PomanderEmergency && c.InCombat && bigPull && !p.IsBossFloor && WitchingReady() && c.SinceStorms >= TimeSpan.FromSeconds(15))
            return (Pomander.Witching, $"{c.Aggro} enemies on us");
        if (cfg.PomanderEmergency && c.SpareWitching && WitchingReady() && c.SinceStorms >= TimeSpan.FromSeconds(15))
            return (Pomander.Witching, $"{c.Aggro} enemies on us: one of three Witchings");
        // No Witching for this pack: Lethargy cuts its attacks to a third (not its casts), and saves the Storms.
        if (cfg.PomanderEmergency && c.InCombat && bigPull && !p.IsBossFloor && !handled && !WitchingReady()
            && p.Floor >= 21 && Fresh(Pomander.Lethargy))
            return (Pomander.Lethargy, $"{c.Aggro} enemies on us and no Witching: Lethargy");
        // No Lethargy either: Storms takes every monster on the floor down to a few HP, so the pull ends in
        // a hit each. It works on the whole floor, not just the pack: kept for the deep floors.
        if (cfg.PomanderEmergency && c.InCombat && bigPull && !p.IsBossFloor && !handled && !WitchingReady()
            && p.Floor >= 31 && Fresh(Pomander.Storms))
            return (Pomander.Storms, $"{c.Aggro} enemies on us and no Witching: Storms");
        // Nor any of those: whoever used one with two or more Hoarhounds on them lived, nine times out of nine.
        if (cfg.PomanderEmergency && c.InCombat && c.DeadlyThree && !p.IsBossFloor && !handled && !WitchingReady()
            && !c.UsedThisFloor.Contains(Pomander.Lethargy) && !c.UsedThisFloor.Contains(Pomander.Storms) && dreadWorks && Fresh(Pomander.Dread))
            return (Pomander.Dread, "three that kill together on us: Dread");

        // The set's hour running out: the dreadnaught one-shots the kills the Pylon still wants. Only healthy (no
        // healing while transformed), with the Pylon still closed, a fight on and no hoard to dig up first. The last one is
        // kept for emergencies until 25 minutes are left.
        if (c.InCombat && title && c.RageForTime && !p.IsBossFloor && !p.PassageActive && c.Aggro >= 1 && !c.HoardAhead
            && c.HpRatio >= 0.6f && dreadWorks && Fresh(Pomander.Dread) && (c.HourEnding || p.Count(Pomander.Dread) >= 2))
            return (Pomander.Dread, "the set's clock is running out: Dread for the kills");
        // A DPS with a spare one and monsters around, early in the floor's kills: at three, the next one stays in its coffer. The last one is
        // kept for the clock and for emergencies.
        if (c.InCombat && title && c.Dps && p.Floor >= 21 && !p.IsBossFloor && p.PassageProgress <= SpareDreadUntil && c.Aggro >= 1
            && c.MonstersNear >= SpareDreadMonsters && !c.HoardAhead
            && c.HpRatio >= 0.6f && dreadWorks && p.Count(Pomander.Dread) >= 2 && Fresh(Pomander.Dread))
            return (Pomander.Dread, "a spare Dread for the kills");
        // No Dread: a spare Storms, a hit each for what's on us. With two or more on us only, since whatever is out of
        // combat heals back up. The last one stays for a Dread Beast.
        if (c.InCombat && title && c.RageForTime && !p.IsBossFloor && !p.PassageActive && c.Aggro >= 2
            && p.Count(Pomander.Storms) >= 2 && Fresh(Pomander.Storms))
            return (Pomander.Storms, "the set's clock is running out: Storms for the kills");

        // ------------------------------------------------------------ emergencies
        if (cfg.PomanderEmergency && c.InCombat && c.HpRatio < c.Plan.EmergencyHp)
        {
            if (title && !c.RaisingArmed && Has(Pomander.Raising))
                return (Pomander.Raising, $"HP {c.HpRatio:P0}: a second life now");
            if (c.Aggro >= 2 && WitchingReady() && c.SinceStorms >= TimeSpan.FromSeconds(15) && !p.IsBossFloor)
                return (Pomander.Witching, $"HP {c.HpRatio:P0} with {c.Aggro} enemies on us");
            if (!c.AllWitched && (p.IsBossFloor || c.HpRatio < 0.5f ? Fresh(Pomander.Steel) : Spare(Pomander.Steel)) && c.SteelLeft <= 0)
                return (Pomander.Steel, $"HP {c.HpRatio:P0}: harden up");
            // Storms ends a fight that's going wrong on any floor but a boss's. Not one that's all witched: potions have the time.
            var goingWrong = !c.AllWitched && (c.Aggro >= 2 || (c.Aggro == 1 && c.HpRatio < LoneMonsterHp));
            if (!p.IsBossFloor && goingWrong && Fresh(Pomander.Storms))
                return (Pomander.Storms, $"HP {c.HpRatio:P0} with {c.Aggro} on us: Storms");
            // The dreadnaught as the last resort past 30, while there's HP left to spend.
            if (title && p.Floor >= 31 && !p.IsBossFloor && dreadWorks && Fresh(Pomander.Dread) && goingWrong && c.HpRatio >= 0.3f)
                return (Pomander.Dread, $"HP {c.HpRatio:P0} with {c.Aggro} on us: Dread to end it");
        }

        // ------------------------------------------------------------ Auto-heal Penalty
        // Monsters out of combat stay at a few HP there: one Storms makes every kill of the floor a hit. The last one stays for
        // a Dread Beast. No Serenity on that floor: without the penalty they'd heal back up.
        var stormsLasts = c.AutoHealPenalty && title && p.Floor >= 31 && !p.IsBossFloor;
        if (stormsLasts && !c.InCombat && !p.PassageActive && p.PassageProgress <= SpareDreadUntil
            && p.Count(Pomander.Storms) >= 2 && Fresh(Pomander.Storms))
            return (Pomander.Storms, "Auto-heal Penalty: monsters won't heal back up");
        var keepPenalty = stormsLasts && c.UsedThisFloor.Contains(Pomander.Storms);

        // ------------------------------------------------------------ cures
        if (cfg.PomanderPurity && c.Pox && Has(Pomander.Purity))
            return (Pomander.Purity, "Pox");
        if (cfg.PomanderSerenity && Fresh(Pomander.Serenity) && c.CureAmnesia)
            return (Pomander.Serenity, "Amnesia: no abilities");
        // Other bad enchantments, and Gloom from 71, only from a stack of two: the last one is kept for a no-items floor.
        if (cfg.PomanderSerenity && !c.InCombat && Fresh(Pomander.Serenity) && p.Count(Pomander.Serenity) >= (p.PassageActive ? 3 : 2)
            && !keepPenalty && (c.BadEnchantment || (p.Floor > 70 && c.Gloom)))
            return (Pomander.Serenity, "Bad floor enchantment");

        if (c.InCombat) return null;

        // Keep a Raising on us all the time: it stays until a KO uses it or the set ends.
        if (cfg.PomanderRaisingOnBoss && title && !c.RaisingArmed && Fresh(Pomander.Raising))
            return (Pomander.Raising, "A second life ready");

        // ------------------------------------------------------------ boss floor, before the pull
        if (p.IsBossFloor && !c.BossEngaged && !c.BossBuffsDone)
        {
            if (cfg.PomanderRaisingOnBoss && title && Fresh(Pomander.Raising) && !c.RaisingArmed)
                return (Pomander.Raising, "Boss ahead: a second life");
            // Steel and Strength on every boss: their big hits hurt from level 81 on, and the fight is the longest
            // stretch of the set's hour (eight minutes of +30% damage).
            bool ForBoss(Pomander x) => Fresh(x) && !Lasts(x);
            if (cfg.PomanderBuffsOnBoss && ForBoss(Pomander.Steel))
                return (Pomander.Steel, "Boss ahead");
            if (cfg.PomanderBuffsOnBoss && ForBoss(Pomander.Strength))
                return (Pomander.Strength, "Boss ahead");
            // No Lethargy: bosses attack as fast with it as without.
            return null;
        }

        // ------------------------------------------------------------ a known killer is close
        if (c.DangerNear && !c.DangerBuffsDone && title)
        {
            // Lethargy first: the dangerous one attacks a third as often, like every other monster on the floor.
            if (Fresh(Pomander.Lethargy) && p.Floor >= 21)
                return (Pomander.Lethargy, "Dangerous monster nearby: slow the floor");
            bool Plenty(Pomander x) => Spare(x) && !Lasts(x) && p.Floor > 30 && p.Count(x) >= 3;
            if (Plenty(Pomander.Steel))
                return (Pomander.Steel, "Dangerous monster nearby");
            if (Plenty(Pomander.Strength))
                return (Pomander.Strength, "Dangerous monster nearby");
        }

        // ------------------------------------------------------------ deep floors
        // From 31 monsters hit about twice as hard as before 21: a pack is worth a spare Steel, then a spare Strength
        // (both last eight minutes, over floors). The last of each stays for the boss.
        if (title && p.Floor >= 31 && !p.IsBossFloor)
            foreach (var x in new[] { Pomander.Steel, Pomander.Strength })
                if (p.Count(x) >= 2 && Fresh(x) && !Lasts(x))
                    return (x, "Deep floor: a spare one for the packs");

        // ------------------------------------------------------------ the clock
        if (c.LastStrengthNow)
            return (Pomander.Strength, "Seven minutes left in the set: it lasts to the end");
        if (title && c.SetLate && !p.IsBossFloor && Spare(Pomander.Strength)
            && !Lasts(Pomander.Strength) && p.Count(Pomander.Strength) >= 2)
            return (Pomander.Strength, "Catching up on the set clock");

        // ------------------------------------------------------------ the hoard
        if (c.HoardSensed && !c.InCombat && !p.IsBossFloor && !c.Plan.Caution && Fresh(Pomander.Intuition))
            return (Pomander.Intuition, "The Accursed Hoard is on this floor");

        // ------------------------------------------------------------ floor start
        if (!c.FloorStartDone && !p.IsBossFloor)
        {
            // From 31 one trap can end the run (the owlet halves max HP and blocks every action): see them or switch
            // them off. The last floor before a boss spends them too, since the boss floor has none.
            var deep = p.Floor >= 31;
            var lastOfSet = p.Floor % 10 == 9 || p.Floor == 98;
            var keepNone = p.Floor >= 71 || lastOfSet;
            var mid = p.Floor >= 21;
            if (title)
            {
                if (mid && p.Count(Pomander.Safety) >= (deep || keepNone ? 1 : 2) && Fresh(Pomander.Safety))
                    return (Pomander.Safety, deep ? "Deep floor: disarm the traps" : "Disarm the traps (a spare Safety)");
                if (mid && p.Count(Pomander.Sight) >= (deep || keepNone ? 1 : 2) && Fresh(Pomander.Sight) && !c.UsedThisFloor.Contains(Pomander.Safety))
                    return (Pomander.Sight, deep ? "Deep floor: show the traps" : "Show the traps (a spare Sight)");
                // The last Lethargy stays for a dangerous monster or a pack.
                if (mid && p.Count(Pomander.Lethargy) >= (deep ? 2 : 3) && Fresh(Pomander.Lethargy))
                    return (Pomander.Lethargy, "Slow the floor (a spare Lethargy)");
                if (p.Floor < 71 && p.Floor % 10 is >= 1 and <= 7 && p.Count(Pomander.Intuition) >= 2 && Fresh(Pomander.Intuition))
                    return (Pomander.Intuition, "Look for the Accursed Hoard (a spare Intuition)");
                if (!lastOfSet && p.Count(Pomander.Flight) >= 1 && Fresh(Pomander.Flight) && (deep || p.Count(Pomander.Flight) >= 2))
                    return (Pomander.Flight, "Fewer monsters on the next floor");
                if (!c.UsedThisFloor.Contains(Pomander.Fortune) && !c.UsedThisFloor.Contains(Pomander.Affluence))
                {
                    var affluenceUseful = !lastOfSet;
                    var killsHere = c.Plan.Clear != Learning.ClearMode.Passage || !affluenceUseful;
                    var first = killsHere ? Pomander.Fortune : Pomander.Affluence;
                    var second = killsHere ? Pomander.Affluence : Pomander.Fortune;
                    foreach (var x in new[] { first, second })
                    {
                        if (x == Pomander.Affluence && !affluenceUseful) continue;
                        if (Has(x))
                            return x == Pomander.Fortune
                                ? (Pomander.Fortune, killsHere ? "Better coffers (a floor of kills)" : "Better coffers")
                                : (Pomander.Affluence, "More coffers on the next floor");
                    }
                }
            }
            else
            {
                if (!lastOfSet && Fresh(Pomander.Affluence))
                    return (Pomander.Affluence, "More coffers on the next floor");
                if (Fresh(Pomander.Fortune))
                    return (Pomander.Fortune, "Better coffers");
            }
        }

        return null;
    }
}
