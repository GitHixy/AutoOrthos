using AutoPalace.Engine;
using Xunit;

namespace AutoOrthos.Tests;

/// <summary>The HP under which a Hyper-Potion goes in.</summary>
public class InstantPotionTests
{
    [Theory]
    [InlineData(24108, 20, 8800, 4821.6f)] // Hyper, a tank deep in Heaven-on-High
    [InlineData(24108, 25, 3600, 3600f)]   // Super, high quality
    [InlineData(12000, 20, 8800, 2400f)]   // Hyper, few HP
    [InlineData(12000, 25, 3600, 3000f)]   // Super, high quality: better there
    [InlineData(0, 20, 8800, 0f)]
    public void APotionHealsAShareUpToItsCap(uint fullHp, int percent, int cap, float healed)
        => Assert.Equal(healed, InstantPotionRule.Heals(fullHp, percent, cap), 1);

    [Theory]
    [InlineData(0, 4, true, 0f)]
    [InlineData(1, 4, true, 0.5f)]
    [InlineData(2, 1, false, 0.5f)]
    [InlineData(3, 1, false, 0.6f)]
    [InlineData(3, 3, false, 0.7f)]
    [InlineData(5, 1, true, 0.7f)]
    [InlineData(10, 1, false, 0.8f)]
    [InlineData(117, 3, false, 0.8f)]
    public void TheLineFollowsTheStock(int inBag, int onUs, bool boss, float line)
        => Assert.Equal(line, InstantPotionRule.Line(inBag, onUs, boss));

    [Theory]
    [InlineData(0, false, 0f)]
    [InlineData(2, true, 0f)]
    [InlineData(2, false, 0.5f)]
    [InlineData(3, false, 0.7f)]
    [InlineData(9, true, 0f)]
    [InlineData(10, true, 0.7f)]
    public void BetweenFightsOnlyWithPlentyUnlessHpDoesNotComeBack(int inBag, bool regenerates, float line)
        => Assert.Equal(line, InstantPotionRule.RestLine(inBag, regenerates));

    [Theory]
    [InlineData(458, 0f, true)]
    [InlineData(458, 4f, true)]
    [InlineData(458, 40f, false)]
    [InlineData(0, 0f, false)]
    public void At_rest_one_about_to_be_ready_is_waited_for(int inBag, float readyIn, bool waits)
        => Assert.Equal(waits, InstantPotionRule.WaitAtRest(inBag, readyIn));

    [Theory]
    [InlineData(true, 0.59f, true)]
    [InlineData(true, 0.5f, true)]
    [InlineData(true, 0.65f, false)]
    [InlineData(false, 0.65f, true)]
    public void ABoughtPotionBeforeTheNextFightOnlyWhenLow(bool scarce, float hp, bool drunk)
        => Assert.Equal(drunk, InstantPotionRule.RestOnTheOther(scarce, hp));
}
