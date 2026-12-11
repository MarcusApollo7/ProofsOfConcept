using Microsoft.Xna.Framework;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.GamePlaySystems.Graphics.GUI;

namespace TheUnbornQueen.GamePlaySystems.Character;

public class BaseCharacter: ISelectable
{
    public string Name { get; set; }
    public string Description { get; }
    public SpriteComponent Sprite { get; set; }
    public Point Location { get; private set; }
    public BaseCharacter(string name, SpriteComponent sprite, string description = "")
    {
        Name = name;
        Sprite = sprite;
        Description = description;
    }
    public SelectionData GetSelectionData()
    {
        return new(Name, Description, [$"Location: {Location.X}, {Location.Y}"]);
    }
    public void MoveCharacter(int x, int y)
    {
        Location = new(x, y);
        Sprite.Move(x, y);
    }
}
