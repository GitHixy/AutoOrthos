using System;

namespace AutoPalace.Engine;

/// <summary>Storms against a Dread Beast: the one thing that brings it down.</summary>
public static class DreadBeastRule
{
    /// <summary>How long the monsters' HP takes to drop after one.</summary>
    public static readonly TimeSpan Settles = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Whether we have the answer to one. A Storms spent earlier on the floor doesn't matter: out of combat the beast is whole
    /// again in half a minute, and the next one works the same. Turned down by the game, it isn't counted on.
    /// </summary>
    public static bool Answer(int storms, bool itemsBlocked, bool refused) => storms > 0 && !itemsBlocked && !refused;

    /// <summary>One just went in: the beast's HP is about to drop, no second one.</summary>
    public static bool OnItsWay(TimeSpan sinceStorms) => sinceStorms < Settles;
}
