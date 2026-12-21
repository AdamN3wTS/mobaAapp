using api.Helpers;
using Xunit;

namespace api.Tests;

public class MapZonesTests
{
    [Theory]
    [InlineData(1000, 1000, MapZones.Base)]
    [InlineData(14000, 14000, MapZones.Base)]
    [InlineData(7500, 7500, MapZones.Mid)]
    [InlineData(1000, 8000, MapZones.Top)]
    [InlineData(8000, 1000, MapZones.Bot)]
    [InlineData(4000, 9000, MapZones.Jungle)]
    public void GetZone_ReturnsExpectedZone(int x, int y, string expected)
        => Assert.Equal(expected, MapZones.GetZone(x, y));

    [Theory]
    [InlineData("TOP", MapZones.Top)]
    [InlineData("MIDDLE", MapZones.Mid)]
    [InlineData("BOTTOM", MapZones.Bot)]
    [InlineData("UTILITY", MapZones.Bot)]
    public void LaneOf_MapsTeamPosition(string position, string expected)
        => Assert.Equal(expected, MapZones.LaneOf(position));

    [Theory]
    [InlineData("JUNGLE")]
    [InlineData(null)]
    public void LaneOf_ReturnsNull_ForNonLane(string? position)
        => Assert.Null(MapZones.LaneOf(position));

    [Fact]
    public void IsLane_OnlyForLaneZones()
    {
        Assert.True(MapZones.IsLane(MapZones.Top));
        Assert.False(MapZones.IsLane(MapZones.Jungle));
        Assert.False(MapZones.IsLane(MapZones.Base));
    }
}
