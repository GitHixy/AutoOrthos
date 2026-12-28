using System;
using System.Linq;

namespace AutoPalace.Engine;

/// <summary>
/// When to call a demiclone: it fights beside us until the next floor and does as much damage as we do, or more, which
/// matters most at a boss. The cast is long and nothing protects us during it, so always before a fight (Maygi).
/// </summary>
public static class DemiclonePolicy
{
    public const byte Unei = 1, Doga = 2, OnionKnight = 3;

    /// <summary>Best at a boss first: the Onion Knight hits hardest and heals us when low, Unei hits least.</summary>
    private static readonly byte[] ByDamage = [OnionKnight, Doga, Unei];

    /// <summary>
    /// From here on the next kill opens the way out more often than not (51 of 78 in the logs; 24 of 106 at the two steps before it),
    /// and the demiclone goes with the floor.
    /// </summary>
    private const int NearlyOpen = 7;

    /// <summary>The slot to use now and why; null for none.</summary>
    /// <param name="stones">Which demiclone each slot holds, 0 for none.</param>
    public static (int Slot, string Why)? Decide(byte[] stones, StoneMoment m)
    {
        if (m.InCombat || m.Aggro > 0) return null;
        var held = stones.Count(s => s != 0);
        if (held == 0) return null;
        if (m.Boss) return (Slot(ByDamage), "the boss ahead");

        // The boss takes the best one: a floor only gets what's left over, and only with monsters still to kill.
        if (held < 2 || m.PassageOpen || m.PassageProgress >= NearlyOpen || m.MonstersNear == 0 || m.Floor % 10 == 9) return null;
        var least = Slot([.. ByDamage.Reverse()]);
        // With three held the silver coffers are left closed, aetherpool included.
        if (held == stones.Length) return (least, "three held: room for the silver coffers");
        return m.SetLate ? (least, "the set's clock: a spare one for the floor") : null;

        int Slot(byte[] order) => order.Select(s => Array.IndexOf(stones, s)).Where(i => i >= 0)
            .DefaultIfEmpty(Array.FindIndex(stones, s => s != 0)).First();
    }
}
