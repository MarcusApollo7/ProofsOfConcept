using Microsoft.Xna.Framework;
using System.Diagnostics;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.GamePlaySystems.Graphics.GUI;

namespace TheUnbornQueen.GamePlaySystems.Character;

public class BaseCharacter: ISelectable
{
    public string Name { get; set; }
    public SpriteComponent Sprite { get; set; }
    public Point Location { get; private set; }
    public BaseCharacter(string name, SpriteComponent sprite)
    {
        Name = name;
        Sprite = sprite;
    }
    public bool OnSelect()
    {
        if (Sprite.OnSelect())
            return true;
        else
            return false;
    }
    public void MoveCharacter(int x, int y)
    {
        Location = new(x, y);
        Sprite.Move(x, y);
    }
}
