namespace TheUnbornQueen.GamePlaySystems.OverworldMap.Paths;

public interface IPathfinderLocation
{
    int X {get; }
    int Y {get; }
    TileLocation ToTileLocation();
}

public record Location(int x, int y): IPathfinderLocation
{
    public int X {get; }= x;
    public int Y {get; }= y;
    public int F;
    public int G;
    public int H;
    public Location Parent;
    public TileLocation ToTileLocation()
    {
        return new(X, Y);
    }
}