using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.GamePlaySystems.Combat;
using TheUnbornQueen.GamePlaySystems.Input;
using TheUnbornQueen.GamePlaySystems.OverworldMap;
using TheUnbornQueen.GamePlaySystems.OverworldMap.Paths;
using static TheUnbornQueen.CoreSystems.Core;

namespace TheUnbornQueen.GamePlaySystems;
public class SceneManager: ISceneManager
{
    public bool Initialized { get; set; } = false;
    public bool Awake { get; set; } = false;
    internal static InputHandler _inputHandler = new();
    internal static CombatManager _combatManager = new();
    internal static AStar Pathfinder = new();
    public void Initialize(SceneContext context)
    {
       
    }
    public void Terminate()
    {

    }
    public void Update(GameTime gameTime)
    {

    }
    public void InitializePathfinder(GameMap gamemap)
    {
        Pathfinder.Initialize(gamemap);
    }
    public static T[] LoadJsonData<T>(string jsonName)
    {
        return Content.Load<T[]>(jsonName);
    }
    public void SleepManager()
    {
        Awake = false;
    }
    public void WakeManager()
    {
        Awake = true;
    }
}


public interface ISceneManager
{
    public bool Initialized { get; set; }
    public bool Awake { get; set; }
    public void Initialize(SceneContext context);
    public void Terminate();
    public void Update(GameTime gameTime);
    public void SleepManager();
    public void WakeManager();
}