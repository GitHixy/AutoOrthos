using System.Numerics;
using AutoPalace.Learning;
using Xunit;

namespace AutoOrthos.Tests;

public class ClosedCorridorsTests
{
    /// <summary>Floor 22, second map: room 12 opens north and south only.</summary>
    private static List<ClosedCorridors.Wall> Room12(int doors)
    {
        var rooms = new int[25];
        rooms[12] = doors;
        return ClosedCorridors.Of(3, 22, 2, rooms);
    }

    [Fact]
    public void The_closed_side_of_a_room_stops_a_walk()
    {
        var walls = Room12(1 | 2);
        Assert.Equal(2, walls.Count);
        Assert.True(ClosedCorridors.Between(new Vector3(293, 1, -300), new Vector3(277, 1, -295), walls));
        Assert.InRange(ClosedCorridors.Room(new Vector3(293, 1, -300), -Vector3.UnitX, 30f, walls), 9f, 11f);
    }

    [Fact]
    public void An_open_side_doesnt()
        => Assert.False(ClosedCorridors.Between(new Vector3(293, 1, -300), new Vector3(277, 1, -295), Room12(1 | 2 | 4)));

    [Fact]
    public void A_walk_inside_the_room_or_away_from_the_wall_is_free()
    {
        var walls = Room12(1 | 2);
        Assert.False(ClosedCorridors.Between(new Vector3(293, 1, -300), new Vector3(286, 1, -310), walls));
        Assert.False(ClosedCorridors.Between(new Vector3(282, 1, -300), new Vector3(293, 1, -300), walls));
    }

    [Fact]
    public void Boss_floors_and_rooms_that_arent_there_have_none()
    {
        Assert.Empty(ClosedCorridors.Of(3, 22, 6, [15, 15, 15]));
        Assert.Empty(Room12(0));
    }

    [Fact]
    public void TheDoorsTellWhereTheRoomsAre()
    {
        var at = ClosedCorridors.Middles(1, 34, 1);
        Assert.InRange(Vector2.Distance(new Vector2(-300f, 364f), at[17]!.Value), 0f, 5f);
        Assert.InRange(Vector2.Distance(new Vector2(-235f, 370f), at[18]!.Value), 0f, 5f);
        // At the edge: its door north gives the x, the rows above the z.
        Assert.Equal(-300f, at[22]!.Value.X, 1);
        Assert.InRange(at[22]!.Value.Y, 405f, 435f);
        Assert.All(ClosedCorridors.Middles(1, 34, 3), m => Assert.Null(m));
    }
}
