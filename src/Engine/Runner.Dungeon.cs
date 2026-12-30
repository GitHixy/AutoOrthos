using System;
using System.Linq;
using System.Numerics;
using AutoPalace.Game;
using Dalamud.Game.ClientState.Objects.Types;

namespace AutoPalace.Engine;

/// <summary>Eureka Orthos's part of the runner (the contract is the core's Runner.Contract).</summary>
public sealed unsafe partial class Runner
{
    /// <summary>The red fog a Dread Beast (Demi-Cochma, Lamia Queen, Meracydian Clone) wears (VBM's Deep Dungeon module).</summary>
    private const uint DreadBeastAura = 2056;

    private DateTime lastDreadBeastNote = DateTime.MinValue;

    // The ten bosses are VBM's (it has a module for each, Excalibur included): nothing of our own on top yet.
    private partial void FightBoss(DateTime now) { }

    private partial void EndBossTactics() { }

    /// <summary>
    /// A Dread Beast on us: no job wins that fight at full HP. Storms puts every monster on the floor, the beast
    /// included, down to a few HP, which makes it one more kill. Never before it's in the fight: out of combat it gets
    /// 10% back every 3 seconds, and is whole again by the time we reach it.
    /// </summary>
    private partial void DungeonMobsFirst(DateTime now)
    {
        var player = GameActions.Player;
        if (player == null || Snap.IsBossFloor || GameActions.IsDead) return;
        var beast = Plugin.ObjectTable.OfType<IBattleNpc>()
            .Where(n => GameActions.IsEnemy(n) && !n.IsDead && n.CurrentHp > 0
                        && n.StatusList.Any(s => s.StatusId == DreadBeastAura)
                        && Vector3.Distance(n.Position, player.Position) < 50f)
            .OrderByDescending(InFight)
            .FirstOrDefault();
        if (beast == null) return;
        // Already brought down (Storms, or a fight going well): nothing to do.
        if (beast.CurrentHp < beast.MaxHp / 10) return;
        // Storms went in moments ago: its HP is about to drop.
        if (pomanderLastUsed.TryGetValue(Pomander.Storms, out var used) && DreadBeastRule.OnItsWay(now - used)) return;
        if (InFight(beast) && Snap.Count(Pomander.Storms) > 0 && !GameActions.HasStatus(Ids.ItemPenalty))
        {
            if (UsePomanderTracked(Pomander.Storms, now))
                Note($"Floor {floor}: a Dread Beast ({beast.En()}) {Vector3.Distance(beast.Position, player.Position):F0} y away: {Palace.Name(Pomander.Storms)}.");
            return;
        }
        if (now - lastDreadBeastNote > TimeSpan.FromMinutes(1))
        {
            lastDreadBeastNote = now;
            Note($"Floor {floor}: a Dread Beast ({beast.En()}) {Vector3.Distance(beast.Position, player.Position):F0} y away, "
                 + $"{Snap.Count(Pomander.Storms)} {Palace.Name(Pomander.Storms)} in the bag{(InFight(beast) ? ", and it's on us" : "")}.");
        }
    }

    private partial void DungeonMobsLate(DateTime now) { }

    // Orthos has no hornets.
    private static partial bool IsRepeatingStinger(IBattleNpc n) => false;

    private partial (Pomander Pomander, string Why)? DecidePomander(PomanderContext c) => ProtomanderPolicy.Decide(c);

    private partial SkillTimer? DungeonSkillTimer(IBattleNpc n, double secondsInFight, bool witched) => null;

    /// <summary>A Dread Beast, unless it's down to its last HP.</summary>
    private static partial bool NeverWake(IBattleNpc n)
        => n.StatusList.Any(s => s.StatusId == DreadBeastAura) && n.CurrentHp >= n.MaxHp / 10;

    private partial bool NeverWakeHandled
        => DreadBeastRule.Answer(Snap.Count(Pomander.Storms), GameActions.HasStatus(Ids.ItemPenalty), pomanderFailures.ContainsKey(Pomander.Storms));

    private partial string? DungeonMovementHold() => null;

    private partial bool DungeonHoldsFocus() => false;

    private partial (int Slot, string Why)? DecideStone(StoneMoment m) => DemiclonePolicy.Decide(Snap.Stones, m);

    private partial string? StoneKept(StoneMoment m) => null;

    private partial void ResetDungeonFloor() { }
}
