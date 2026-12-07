namespace TheUnbornQueen.CoreSystems.Graphics.GUI;

public class SceneComponent: GUIComponent
{
    protected IGUIContext Context { get; }
    public SceneComponent(IGUIContext context) : base()
    {
        Context = context;
    }
}
