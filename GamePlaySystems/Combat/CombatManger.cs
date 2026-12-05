using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.GamePlaySystems.Character.Items;
using TheUnbornQueen.GamePlaySystems.Combat.TurnLogic;
using TheUnbornQueen.GamePlaySystems.Input;
using TheUnbornQueen.GamePlaySystems.OverworldMap;
using TheUnbornQueen.GamePlaySystems.OverworldMap.Paths;
using static TheUnbornQueen.CoreSystems.Core;

namespace TheUnbornQueen.GamePlaySystems.Combat;

public class CombatManager: ISceneManager
{
    public bool Initialized { get; set; } = false;
    public bool Awake { get; set; } = false;
    internal TurnManager _TurnManager = new();
    internal CombatUIManager _CombatUI;
    internal GameMap _map;
    internal List<ScreenElement> ScreenElements { get; private set; }
    public void Initialize(IContext context)
    {

        ScreenElements = context.ScreenElements;
        _TurnManager.Initialize(context.ScreenElements);

        Initialized = true;
        Awake = true;
    }
    public void Terminate()
    {
        Initialized = false;
        Awake = false;
    }
    public void LoadContent()
    {
        string atlasString = "images/atlas-definition.xml";

        _CombatUI.Initialize(Core.GraphicsDevice);
        _map = new("tilemap-walk-definition.xml");
        _map.LoadContent();
        BaseCombatant hero1 = new PlayerCombatant("slime-animation", atlasString, 25, 10, 10, 1, 1, new(5, 5), SceneManager.Pathfinder);
        Weapon sword = new()
        {
            MoneyValue = 55,
            Weight = 5,
            Attacks = [new BasicAttack(), new SwordHeavyAttack()]
        };
        BaseCombatant enemy1 = new BasicEnemy("bat-animation", atlasString, 15, 7.5f, 7.5f, .5f, .5f, new(4, 4), SceneManager.Pathfinder);
        hero1.Equip(sword, EquipableLocation.Right_Hand);
        enemy1.Equip(sword, EquipableLocation.Right_Hand);
    }
    public void Update(GameTime gameTime)
    {
        _TurnManager.Update(gameTime);
        _CombatUI.Update(gameTime);
    }
    public void Draw(SpriteBatch spriteBatch)
    {
        _CombatUI.Draw(spriteBatch);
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