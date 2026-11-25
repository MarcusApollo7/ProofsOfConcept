using System;
using POCLibrary.Combat.Actions;

namespace POCLibrary.Combat.Logic;

public delegate void OnSetPathHandler<PathEventArgs>(IMoveable sender, PathEventArgs e);

public class PathEventArgs: EventArgs
{
    public string Message {get; set;}
    public Act PathAct {get; set;}
}

public interface IMoveable
{
    TileLocation TileLocation {get; set;}
    int TilesPerMove {get; set; }
    void MoveToNewLocation(TileLocation newLocation);
    void MoveAlongPath(Act path);
}