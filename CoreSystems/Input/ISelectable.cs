using System;
using System.Collections.Generic;

namespace TheUnbornQueen.CoreSystems.Input;

public interface ISelectable
{
    SelectionData GetSelectionData();
    void HandleInput();
}

public sealed record SelectionData(
    string Name,
    string Description,
    IReadOnlyList<string> OtherText);


internal class SelectEventArgs(string message): EventArgs
{
    public string Message { get; set; } = message;
}
internal delegate void SelectEventHandler<SelectEventArgs>(ISelectable sender, SelectEventArgs e);