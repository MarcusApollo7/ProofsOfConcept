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
    public event SelectEventHandler<SelectEventArgs> SelectHandler;
    public void OnSelect()
    {
        if (Sprite.OnSelect())
            SelectHandler?.Invoke(this, new("HELLO"));
    }
    public void MoveCharacter(int x, int y)
    {
        Location = new(x, y);
        Sprite.Move(x, y);
    }
}
