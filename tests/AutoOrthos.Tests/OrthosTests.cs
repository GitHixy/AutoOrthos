using AutoPalace.Dungeons;
using AutoPalace.Engine;
using AutoPalace.Game;
using AutoPalace.Learning;
using AutoPalace.Models;
using Xunit;

namespace AutoOrthos.Tests;

/// <summary>Eureka Orthos's profile: the values the rest of the plugin builds on.</summary>
public class OrthosProfileTests
{
    private static readonly IDungeonProfile P = Dungeon.Current;

    [Fact]
    public void Identity()
    {
        Assert.Equal("AutoOrthos", P.PluginName);
        Assert.Equal("autoorthos", P.SiteApi);
        Assert.Equal(3u, P.DeepDungeonId);
        Assert.Equal(100, P.LastFloor);
        Assert.Equal(21, P.ShortcutFloor);
    }

    [Theory]
    [InlineData(10, true)]
    [InlineData(90, true)]
    [InlineData(99, true)]
    [InlineData(100, true)]
    [InlineData(95, false)]
    [InlineData(1, false)]
    public void BossFloors(int floor, bool boss) => Assert.Equal(boss, P.IsBossFloor(floor));

    // Excalibur falls on 99, but the climb is only over at floor 100's exit: leaving from 99 would lose it.
    [Theory]
    [InlineData(90, true)]
    [InlineData(99, false)]
    [InlineData(100, true)]
    public void OnlyTheTenthFloorBanksASet(int floor, bool banks) => Assert.Equal(banks, AutoPalace.Engine.SetEnd.Banks(floor));

    [Theory]
    [InlineData(85, 90)]
    [InlineData(91, 99)]
    [InlineData(99, 99)]
    [InlineData(100, 100)]
    public void TheBossAhead(int floor, int boss) => Assert.Equal(boss, AutoPalace.Engine.SetEnd.BossFloor(floor, P.IsBossFloor));

    [Theory]
    [InlineData(20u, Pomander.Lethargy)]
    [InlineData(21u, Pomander.Storms)]
    [InlineData(22u, Pomander.Dread)]
    [InlineData(23u, Pomander.Safety)]
    [InlineData(26u, Pomander.Steel)]
    [InlineData(32u, Pomander.Witching)]
    [InlineData(33u, Pomander.Serenity)]
    [InlineData(34u, Pomander.Intuition)]
    [InlineData(35u, Pomander.Raising)]
    [InlineData(12u, Pomander.None)]
    [InlineData(36u, Pomander.None)]
    public void SheetRowsAreTheProtomanders(uint row, Pomander item) => Assert.Equal(item, P.ItemOfRow(row));

    [Fact]
    public void SixteenItemsNoneFromThePalace()
    {
        Assert.Equal(16, P.Items.Length);
        Assert.DoesNotContain(Pomander.Rage, P.Items);
        Assert.DoesNotContain(Pomander.Lust, P.Items);
        Assert.DoesNotContain(Pomander.Resolution, P.Items);
    }

    [Fact]
    public void RevealedTrapsIncludeThePalaceKinds()
    {
        Assert.Equal(2007182u, P.TrapObjects[0]);   // the landmine
        Assert.Contains(2007184u, P.TrapObjects);
        Assert.Contains(2013284u, P.TrapObjects);
    }

    [Fact]
    public void NamesAreProtomanders() => Assert.Equal("Protomander of Storms", P.ItemName(Pomander.Storms));

    [Theory]
    [InlineData(1, 82)]
    [InlineData(25, 90)]
    [InlineData(60, 90)]
    public void WantedLevelReachesTheCap(int floor, int level) => Assert.Equal(level, P.WantedLevel(floor));
}

/// <summary>
/// The protomander rules: each test is one situation and the protomander (or none) it should give. A failing test
/// means a rule changed: on purpose, update the test; by accident, fix the rule.
/// </summary>
public class ProtomanderPolicyTests
{
    private static readonly Arm Steady = new("steady", "Level: level up, then the Pylon", ClearMode.Leveling, 0, 1);

    private static PomanderContext Ctx(int floor, RunKind kind = RunKind.Title) => new()
    {
        Palace = new PalaceSnapshot { InPalace = true, Floor = floor },
        Config = new Configuration(),
        Kind = kind,
        Plan = new FloorPlan(Steady, Steady.Clear, Steady.MaxPull, true, false, false, 0.45, "test"),
        HpRatio = 1f,
        FloorStartDone = true,
        BossBuffsDone = true,
        DangerBuffsDone = true,
    };

    private static PomanderContext With(PomanderContext c, params (Pomander P, int N)[] bag)
    {
        foreach (var (p, n) in bag) c.Palace.Pomanders[(int)p] = n;
        return c;
    }

    private static Pomander? Pick(PomanderContext c) => ProtomanderPolicy.Decide(c)?.Pomander;

    [Theory]
    [InlineData(18, 2, false, true)]
    [InlineData(18, 1, false, false)]
    [InlineData(21, 1, false, true)]
    [InlineData(59, 1, true, false)]   // the Pylon is open: the next floor may need it more
    [InlineData(59, 2, true, false)]
    [InlineData(59, 3, true, true)]    // a full stack
    public void SerenityLiftsAnItemPenalty(int floor, int count, bool open, bool used)
    {
        var c = With(Ctx(floor), (Pomander.Serenity, count));
        c.ItemPenalty = true;
        if (open) c.Palace.PassageProgress = 11;
        Assert.Equal(used ? Pomander.Serenity : null, Pick(c));
    }

    [Fact]
    public void EmptyBagGivesNothing() => Assert.Null(Pick(Ctx(15)));

    [Fact]
    public void WitchingForAPackOfThree()
    {
        var c = With(Ctx(35), (Pomander.Witching, 1), (Pomander.Storms, 1));
        c.InCombat = true;
        c.Aggro = 3;
        Assert.Equal(Pomander.Witching, Pick(c));
    }

    [Fact]
    public void StormsForAPackWithNoWitchingOnDeepFloors()
    {
        var c = With(Ctx(35), (Pomander.Storms, 1));
        c.InCombat = true;
        c.Aggro = 3;
        Assert.Equal(Pomander.Storms, Pick(c));
    }

    [Theory]
    [InlineData(2, false, false, true)]
    [InlineData(0, false, false, false)]
    [InlineData(2, true, false, false)]
    [InlineData(2, false, true, false)]
    public void AStormsInTheBagAnswersADreadBeast(int storms, bool blocked, bool refused, bool answer)
        => Assert.Equal(answer, DreadBeastRule.Answer(storms, blocked, refused));

    [Theory]
    [InlineData(1, true)]
    [InlineData(600, false)]   // spent ten minutes ago: the beast has healed
    public void OnlyAStormsJustUsedIsWaitedFor(int seconds, bool wait)
        => Assert.Equal(wait, DreadBeastRule.OnItsWay(TimeSpan.FromSeconds(seconds)));

    [Theory]
    [InlineData(37, 5, 2, Pomander.Storms)]     // a spare one on a crowd: the Witching is saved
    [InlineData(37, 5, 1, Pomander.Witching)]   // the last Storms stays for a Dread Beast
    [InlineData(25, 5, 2, Pomander.Witching)]
    public void ASpareStormsBeforeTheWitching(int floor, int aggro, int storms, Pomander expected)
    {
        var c = With(Ctx(floor), (Pomander.Witching, 3), (Pomander.Storms, storms));
        c.InCombat = true;
        c.TankPacks = true;
        c.Aggro = aggro;
        Assert.Equal(expected, Pick(c));
    }

    [Theory]
    [InlineData(true, Pomander.Witching, Pomander.Witching)]
    [InlineData(true, Pomander.Lethargy, Pomander.Lethargy)]
    [InlineData(true, Pomander.Storms, Pomander.Storms)]
    [InlineData(true, Pomander.Dread, Pomander.Dread)]
    [InlineData(false, Pomander.Dread, null)]    // an ordinary pack of three is a tank's plan
    [InlineData(false, Pomander.Witching, null)]
    public void ThreeHoarhoundsAreWorthWhateverIsInTheBag(bool hoarhounds, Pomander held, Pomander? expected)
    {
        var c = With(Ctx(48), (held, 1));
        c.InCombat = c.TankPacks = true;
        c.Aggro = 3;
        c.DeadlyThree = hoarhounds;
        Assert.Equal(expected, Pick(c));
    }

    [Theory]
    [InlineData(68, 2, 0, false, Pomander.Storms)]
    [InlineData(68, 1, 0, false, null)]         // the last one stays for a Dread Beast
    [InlineData(68, 2, 8, false, null)]         // the Pylon is nearly open
    [InlineData(68, 2, 0, true, null)]          // spent here already: no Serenity, they'd heal back up
    [InlineData(25, 2, 0, false, Pomander.Serenity)]
    public void AStormsLastsUnderAutoHealPenalty(int floor, int storms, int progress, bool used, Pomander? expected)
    {
        var c = With(Ctx(floor), (Pomander.Storms, storms), (Pomander.Serenity, floor == 25 || used ? 2 : 1));
        c.AutoHealPenalty = c.BadEnchantment = true;
        c.Palace.PassageProgress = progress;
        if (used) c.UsedThisFloor.Add(Pomander.Storms);
        Assert.Equal(expected, Pick(c));
    }

    [Theory]
    [InlineData(4, null)]                       // that pack is witched already
    [InlineData(40, Pomander.Storms)]
    public void NoStormsRightAfterAWitching(int secondsAgo, Pomander? expected)
    {
        var c = With(Ctx(37), (Pomander.Witching, 2), (Pomander.Storms, 2));
        c.InCombat = true;
        c.TankPacks = true;
        c.Aggro = 6;
        c.UsedThisFloor.Add(Pomander.Witching);
        c.SinceWitching = TimeSpan.FromSeconds(secondsAgo);
        Assert.Equal(expected, Pick(c));
    }

    [Fact]
    public void NoWitchingRightAfterAStorms()
    {
        var c = With(Ctx(37), (Pomander.Witching, 2), (Pomander.Storms, 1));
        c.InCombat = true;
        c.TankPacks = true;
        c.Aggro = 6;
        c.UsedThisFloor.Add(Pomander.Storms);
        c.SinceStorms = TimeSpan.FromSeconds(3);
        Assert.Null(Pick(c));
    }

    [Theory]
    [InlineData(1, 0.42f, Pomander.Storms, null)]  // a single monster: Steel and potions first
    [InlineData(1, 0.35f, Pomander.Storms, Pomander.Storms)]
    [InlineData(2, 0.42f, Pomander.Storms, Pomander.Storms)]
    [InlineData(1, 0.42f, Pomander.Dread, null)]
    [InlineData(1, 0.35f, Pomander.Dread, Pomander.Dread)]
    public void ALoneMonsterTakesLowHp(int aggro, float hp, Pomander held, Pomander? expected)
    {
        var c = With(Ctx(31), (held, 1));
        c.InCombat = true;
        c.Aggro = aggro;
        c.HpRatio = hp;
        Assert.Equal(expected, Pick(c));
    }

    [Theory]
    [InlineData(true, null)]
    [InlineData(false, Pomander.Storms)]
    public void NothingMoreOnAWitchedPack(bool witched, Pomander? expected)
    {
        var c = With(Ctx(37), (Pomander.Storms, 1));
        c.InCombat = true;
        c.Aggro = 2;
        c.HpRatio = 0.36f;
        c.UsedThisFloor.Add(Pomander.Witching);
        c.SinceWitching = TimeSpan.FromSeconds(4);
        c.AllWitched = witched;
        Assert.Equal(expected, Pick(c));
    }

    [Fact]
    public void StormsIsKeptForTheDeepFloors()
    {
        var c = With(Ctx(15), (Pomander.Storms, 1));
        c.InCombat = true;
        c.Aggro = 3;
        Assert.Null(Pick(c));
    }

    [Theory]
    [InlineData(2, 2, false, Pomander.Storms)]
    [InlineData(1, 2, false, null)] // the last one is a Dread Beast's
    [InlineData(2, 1, false, null)] // one monster isn't worth it
    [InlineData(2, 2, true, null)]  // the Pylon is open: no kill needed
    public void ASpareStormsForTheClock(int count, int aggro, bool open, Pomander? expected)
    {
        var c = With(Ctx(25), (Pomander.Storms, count));
        if (open) c.Palace.PassageProgress = 11;
        c.InCombat = true;
        c.Aggro = aggro;
        c.RageForTime = true;
        Assert.Equal(expected, Pick(c));
    }

    [Theory]
    [InlineData(3, 2, false, true)]
    [InlineData(2, 2, false, false)] // kept for three
    [InlineData(3, 1, false, false)]
    [InlineData(3, 2, true, false)]  // a pack the tank took
    public void One_of_three_witchings_goes_on_two_monsters(int count, int aggro, bool packs, bool used)
    {
        var c = With(Ctx(35), (Pomander.Witching, count));
        c.InCombat = true;
        c.Aggro = aggro;
        c.TankPacks = packs;
        Assert.Equal(used ? Pomander.Witching : null, Pick(c));
    }

    [Theory]
    [InlineData(38, 400, 0, Pomander.Strength)]
    [InlineData(38, 480, 0, null)]      // the boss may still need it
    [InlineData(38, 400, 300, null)]    // one is running already
    [InlineData(40, 400, 0, null)]      // the boss floor has its own rule
    public void The_last_strength_goes_when_it_covers_the_rest_of_the_set(int floor, int setLeft, int running, Pomander? expected)
    {
        var c = With(Ctx(floor), (Pomander.Strength, 1));
        c.SetLeft = setLeft;
        c.StrengthLeft = running;
        Assert.Equal(expected, Pick(c));
    }

    [Theory]
    [InlineData(2, Pomander.Strength)]
    [InlineData(1, null)] // the last one is the boss's
    public void ASpareStrengthForTheClock(int count, Pomander? expected)
    {
        var c = With(Ctx(25), (Pomander.Strength, count));
        c.SetLate = true;
        Assert.Equal(expected, Pick(c));
    }

    [Theory]
    [InlineData(31, 2, 0, Pomander.Steel)]
    [InlineData(31, 1, 0, null)]            // the last one is the boss's
    [InlineData(31, 2, 300, null)]          // still running from the floor before
    [InlineData(25, 2, 0, null)]
    public void ASpareSteelForTheDeepFloors(int floor, int count, int left, Pomander? expected)
    {
        var c = With(Ctx(floor), (Pomander.Steel, count));
        c.SteelLeft = left;
        Assert.Equal(expected, Pick(c));
    }

    [Fact]
    public void StrengthOnAnEarlyBoss()
    {
        var c = With(Ctx(20), (Pomander.Strength, 1));
        c.BossBuffsDone = false;
        Assert.Equal(Pomander.Strength, Pick(c));
    }

    [Fact]
    public void NoDreadUnderKnockbackPenalty()
    {
        var c = With(Ctx(45), (Pomander.Dread, 1));
        c.InCombat = true;
        c.Aggro = 1;
        c.RageForTime = c.HourEnding = true;
        c.KnockbackPenalty = true;
        Assert.Null(Pick(c));
    }

    [Theory]
    [InlineData(1, true, true)]
    [InlineData(1, false, false)] // behind schedule early in the hour: the last one is for an emergency
    [InlineData(2, false, true)]
    public void DreadWhenTheClockRunsOut(int count, bool hourEnding, bool used)
    {
        var c = With(Ctx(45), (Pomander.Dread, count));
        c.InCombat = true;
        c.Aggro = 1;
        c.RageForTime = true;
        c.HourEnding = hourEnding;
        Assert.Equal(used ? Pomander.Dread : null, Pick(c));
    }

    [Theory]
    [InlineData(25, 2, 0, true, true)]
    [InlineData(25, 1, 0, true, false)]  // the last one is kept
    [InlineData(25, 2, 8, true, false)]  // the Pylon is nearly open
    [InlineData(15, 3, 0, true, false)]
    [InlineData(25, 3, 0, false, false)] // tanks and healers keep theirs
    public void ADpsSpendsASpareDreadOnTheKills(int floor, int count, int progress, bool dps, bool used)
    {
        var c = With(Ctx(floor), (Pomander.Dread, count));
        c.InCombat = true;
        c.Aggro = 1;
        c.MonstersNear = 3;
        c.Dps = dps;
        c.Palace.PassageProgress = progress;
        Assert.Equal(used ? Pomander.Dread : null, Pick(c));
    }

    [Theory]
    [InlineData(3, false, false, true)]
    [InlineData(2, false, false, false)] // too few monsters around for it
    [InlineData(5, true, false, false)]  // the hoard first
    [InlineData(5, true, true, false)]
    [InlineData(1, false, true, true)]   // the clock takes whatever is there
    public void NoDreadOnTheWayToTheHoard(int near, bool hoard, bool late, bool used)
    {
        var c = With(Ctx(25), (Pomander.Dread, 2));
        c.InCombat = c.Dps = true;
        c.Aggro = 1;
        c.MonstersNear = near;
        c.HoardAhead = hoard;
        c.RageForTime = late;
        Assert.Equal(used ? Pomander.Dread : null, Pick(c));
    }

    [Theory]
    [InlineData(15, 3, false)]
    [InlineData(25, 2, false)]
    [InlineData(25, 3, true)]
    [InlineData(35, 1, false)] // the last one waits for a killer or a pack
    [InlineData(35, 2, true)]
    public void ASpareLethargyAtTheStartOfAFloor(int floor, int count, bool used)
    {
        var c = With(Ctx(floor), (Pomander.Lethargy, count));
        c.FloorStartDone = false;
        Assert.Equal(used ? Pomander.Lethargy : null, Pick(c));
    }

    [Fact]
    public void LethargyForAPackBeforeStorms()
    {
        var c = With(Ctx(35), (Pomander.Lethargy, 1), (Pomander.Storms, 1));
        c.InCombat = true;
        c.Aggro = 3;
        Assert.Equal(Pomander.Lethargy, Pick(c));
    }

    [Fact]
    public void BossGetsSteelAndNoLethargy()
    {
        var c = With(Ctx(60), (Pomander.Steel, 1), (Pomander.Lethargy, 1));
        c.BossBuffsDone = false;
        Assert.Equal(Pomander.Steel, Pick(c));
        c.UsedThisFloor.Add(Pomander.Steel);
        c.SteelLeft = 300;
        Assert.Null(Pick(c));
    }

    [Fact]
    public void RaisingKeptArmed()
    {
        var c = With(Ctx(12), (Pomander.Raising, 1));
        Assert.Equal(Pomander.Raising, Pick(c));
    }

    [Fact]
    public void TrapsSeenEveryDeepFloor()
    {
        var c = With(Ctx(41), (Pomander.Sight, 1));
        c.FloorStartDone = false;
        Assert.Equal(Pomander.Sight, Pick(c));
    }

    [Fact]
    public void SpareSightOnlyBeforeTheDeepFloors()
    {
        var c = With(Ctx(22), (Pomander.Sight, 1));
        c.FloorStartDone = false;
        Assert.Null(Pick(c));
        c.Palace.Pomanders[(int)Pomander.Sight] = 2;
        Assert.Equal(Pomander.Sight, Pick(c));
    }
}

/// <summary>Which moves are hidden from behind a wall, read from the community notes.</summary>
public class LineOfSightTests
{
    private static BeastAbility Move(string note, string warning) => new() { Note = note, Warning = warning };

    [Theory]
    // The Orthos Behemoth's Ecliptic Meteor: the room-wide one this is for.
    [InlineData("huge pointblank AoE enrage with long cast time; can be LoSed. Used at 40% HP", "explosion", true)]
    [InlineData("huge pointblank AoE sacrificial enrage; can be LoSed. Used at 30% HP", "explosion", true)]
    [InlineData("huge untelegraphed sacrificial AoE enrage; can be LoSed. Used at 30% HP", "explosion", true)]
    [InlineData("untelegraphed huge pointblank AoE; can be LoSed", "other", true)]
    // Negations don't count.
    [InlineData("telegraphed line AoE; cannot be LoSed", "", false)]
    [InlineData("telegraphed donut AoE; CANNOT be LoSed", "donut", false)]
    [InlineData("huge telegraphed pointblank AoE; inflicts terror (15s); can be interrupted; cannot be LoSed", "pointblank", false)]
    // Cones are dodged from behind; gap closers and most charges aren't hidden from.
    [InlineData("huge frontal 180 degree AoE with late telegraph - get behind; can also be LoSed", "directional", false)]
    [InlineData("gap closer (can be LoSed)", "", false)]
    [InlineData("telegraphed charge attack; can be LoSed (and will otherwise kill you)", "other", true)]
    [InlineData("charge attack on marked player; can be LoSed", "other", false)]
    public void HideFrom(string note, string warning, bool hide) => Assert.Equal(hide, Move(note, warning).HideFrom);

    [Theory]
    [InlineData("huge pointblank AoE; can be interrupted or LoSed", true, true)]
    [InlineData("huge pointblank AoE; can be LoSed", false, false)]
    [InlineData("untelegraphed AoE; can be interrupted", true, false)]
    [InlineData("untelegraphed huge pointblank AoE; inflicts temporary misdirection (6s). Can be interrupted", true, true)]
    public void TheInterruptIsKeptForARoomWideBlast(string note, bool interruptible, bool kept)
        => Assert.Equal(kept, new BeastAbility { Note = note, Warning = "other", Interruptible = interruptible }.KeepsInterrupt);
}

/// <summary>How many exchanges the shop buys: Eureka Orthos's node gives 20 potions for one fragment.</summary>
public class PotionExchangeTests
{
    private static readonly PotionOffer Orthos = new(1770634, "Exchange artifacts", 38941, "Orthos Aetherpool Fragment", 1, 20);
    private static readonly PotionOffer OneEach = new(1, "Potions", 2, "Potsherd", 1, 1);

    [Theory]
    [InlineData(0, 20, 10, 1)]    // 0 to 20: one fragment, not twenty
    [InlineData(4, 20, 10, 1)]    // 16 short: still one
    [InlineData(0, 60, 10, 3)]
    [InlineData(0, 60, 2, 2)]     // two fragments left: two
    [InlineData(20, 20, 10, 0)]
    [InlineData(990, 999, 10, 0)] // no room in the stack for 20 more
    public void Orthos20(int have, int target, int fragments, int expected)
        => Assert.Equal(expected, PotionShop.Exchanges(have, target, fragments, Orthos));

    [Fact]
    public void OneForOne() => Assert.Equal(15, PotionShop.Exchanges(5, 20, 100, OneEach));
}
