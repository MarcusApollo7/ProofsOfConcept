using POCLibrary.Combat.Logic;

namespace POCLibrary.Combat.Graphics.Animation;

public interface IAnimatable
{
    void MoveToNewLocation(TileLocation tileLocation);
}