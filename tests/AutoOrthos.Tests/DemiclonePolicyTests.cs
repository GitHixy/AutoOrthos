using AutoPalace.Engine;
using Xunit;

namespace AutoOrthos.Tests;

public class DemiclonePolicyTests
{
    private const byte Unei = DemiclonePolicy.Unei, Doga = DemiclonePolicy.Doga, Onion = DemiclonePolicy.OnionKnight;

    private static StoneMoment Floor(int floor, bool boss = false, bool late = false, bool open = false, bool combat = false, int near = 3)
        => new(floor, boss, combat, combat ? 1 : 0, 1f, 0.45f, true, open, late, false) { MonstersNear = near };

    private static int? Slot(byte[] stones, StoneMoment m) => DemiclonePolicy.Decide(stones, m)?.Slot;

    [Fact]
    public void TheBossGetsTheHardestHitter()
    {
        Assert.Equal(2, Slot([Unei, Doga, Onion], Floor(30, boss: true)));
        Assert.Equal(1, Slot([Unei, Doga, 0], Floor(30, boss: true)));
        Assert.Equal(0, Slot([Unei, 0, 0], Floor(99, boss: true)));
        Assert.Null(Slot([0, 0, 0], Floor(30, boss: true)));
    }

    /// <summary>The cast is long and nothing protects us while it goes on.</summary>
    [Fact]
    public void NeverInAFight()
    {
        Assert.Null(Slot([Onion, 0, 0], Floor(30, boss: true, combat: true)));
        Assert.Null(Slot([Unei, Doga, Onion], Floor(25, combat: true)));
    }

    [Fact]
    public void AFloorGetsOnlyWhatTheBossCanSpare()
    {
        Assert.Equal(1, Slot([Onion, Unei, Doga], Floor(25)));
        Assert.Equal(0, Slot([Onion, Onion, Onion], Floor(25)));
        Assert.Null(Slot([Onion, Unei, 0], Floor(25)));
        Assert.Equal(1, Slot([Onion, Unei, 0], Floor(25, late: true)));
        Assert.Null(Slot([Onion, 0, 0], Floor(25, late: true)));
    }

    [Fact]
    public void NotWhereItWouldBeWasted()
    {
        Assert.Null(Slot([Onion, Unei, Doga], Floor(29)));
        Assert.Null(Slot([Onion, Unei, Doga], Floor(25, open: true)));
        Assert.Null(Slot([Onion, Unei, Doga], Floor(25, near: 0)));
    }

    [Fact]
    public void NotWithTheWayOutAboutToOpen()
    {
        Assert.Null(Slot([Doga, Doga, Doga], Floor(57, late: true) with { PassageProgress = 7 }));
        Assert.Equal(0, Slot([Doga, Doga, Doga], Floor(57, late: true) with { PassageProgress = 6 }));
        Assert.Equal(0, Slot([Doga, 0, 0], Floor(60, boss: true) with { PassageProgress = 11 }));
    }
}
