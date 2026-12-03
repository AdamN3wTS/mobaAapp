namespace api.Helpers;

public static class MapZones
{
    public const string Top = "TOP";
    public const string Mid = "MID";
    public const string Bot = "BOT";
    public const string Jungle = "JUNGLE";
    public const string Base = "BASE";

    private const int Edge = 2500;       
    private const int FarEdge = 12500;
    private const int MidWidth = 1500;   

    public static string GetZone(int x, int y)
    {
        if ((x < Edge && y < Edge) || (x > FarEdge && y > FarEdge)) return Base;
        if (Math.Abs(x - y) < MidWidth) return Mid;
        if (x < Edge || y > FarEdge) return Top;
        if (y < Edge || x > FarEdge) return Bot;
        return Jungle;
    }

    public static string? LaneOf(string? teamPosition) => teamPosition switch
    {
        "TOP" => Top,
        "MIDDLE" => Mid,
        "BOTTOM" or "UTILITY" => Bot,
        _ => null
    };

    public static bool IsLane(string zone) => zone is Top or Mid or Bot;
}
