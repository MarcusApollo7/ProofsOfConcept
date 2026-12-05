using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Drawing;
using TheUnbornQueen.GamePlaySystems.Combat;
using TheUnbornQueen.GamePlaySystems.Input;
using TheUnbornQueen.GamePlaySystems.OverworldMap;
using TheUnbornQueen.GamePlaySystems.OverworldMap.Paths;
using static TheUnbornQueen.CoreSystems.Core;

namespace TheUnbornQueen.GamePlaySystems;
public class SceneManager
{
    internal static InputHandler _inputHandler = new();
    internal static CombatManager _combatManager = new();
    internal static AStar Pathfinder = new();
    public void LoadContent()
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
}


public interface ISceneManager
{
    public bool Initialized { get; set; }
    public bool Awake { get; set; }
    public void Initialize(IContext context);
    public void Terminate();
    public void LoadContent();
    public void Update(GameTime gameTime);
    public void Draw(SpriteBatch spriteBatch);
    public void SleepManager();
    public void WakeManager();
}