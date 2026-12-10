using Microsoft.Xna.Framework;
using System;
using TheUnbornQueen.CoreSystems.Graphics.GUI;

namespace TheUnbornQueen.CoreSystems.Input;

public interface ISelectable
{
    event SelectEventHandler<SelectEventArgs> SelectHandler;
    protected void OnSelect();
}

public class SelectEventArgs(string message): EventArgs
{
    public string Message { get; set; } = message;
}
public delegate void SelectEventHandler<SelectEventArgs>(ISelectable sender, SelectEventArgs e);