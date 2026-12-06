using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

using TheUnbornQueen.GamePlaySystems.Graphics;
using TheUnbornQueen.GamePlaySystems.OverworldMap;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.CoreSystems.Graphics.GUI;

namespace TheUnbornQueen.GamePlaySystems.Combat.TurnLogic;

public abstract class Act : GUIComponent
{
    public readonly int TurnNum;
    public IAction Action {get; }
    public BaseCombatant Actor {get; }
    public List<TileLocation> TilesActedUpon {get; set;}
    private Color ActColor;
    private Rectangle[] _rectangles;
    public int TileNumber {get => TilesActedUpon.Count; }
    public Act(IAction action, BaseCombatant actorcombatant, List<TileLocation> positionsactedupon, Color color)
    {
        Action = action;
        Actor = actorcombatant;
        TilesActedUpon = positionsactedupon;
        _rectangles = new Rectangle[positionsactedupon.Count];
        UpdateRectangles();
        ActColor = color;
    }
    public void UpdateRectangles()
    {
        if (_rectangles.Length != TilesActedUpon.Count)
            _rectangles = new Rectangle[TilesActedUpon.Count];

        for(int i = 0; i < TileNumber; i++)
        {
            float left = TilesActedUpon[i].X * Helper.RenderedTileWidth;
            float top = TilesActedUpon[i].Y * Helper.RenderedTileHeight;
            float right = (TilesActedUpon[i].X + 1) * Helper.RenderedTileWidth;
            float bottom = (TilesActedUpon[i].Y + 1) * Helper.RenderedTileHeight;
            int x = (int)MathF.Floor(left);
            int y = (int)MathF.Floor(top);
            _rectangles[i] = new(
                x,
                y,
                (int)MathF.Ceiling(right) - x,
                (int)MathF.Ceiling(bottom) - y);
        }
    }
    public override void Draw(SpriteBatch spriteBatch)
    {
        UpdateRectangles();
        for(int i = 0; i < TileNumber; i++)
        {
            spriteBatch.Draw(
                GUIManager._whiteRectangle, 
                _rectangles[i], 
                null, 
                ActColor * 0.4f, 
                0f, 
                new(0, 0), 
                SpriteEffects.None, 
                GameGraphicsConstants.ActDepth);
        }
    }
}

public class MoveAct: Act
{
    public MoveAction Move {get; set;}
    public MoveAct(IAction action, BaseCombatant actorcombatant, List<TileLocation> positionsactedupon, Color color): base(action, actorcombatant, positionsactedupon, color)
    {
        if (action is MoveAction move)
            Move = move;
        else
            throw new ArgumentException("MoveAct action must be a Move");
        
    }
}

public class AttackAct: Act
{
    public Attack Attack {get; set;}
    public AttackAct(IAction action, BaseCombatant actorcombatant, List<TileLocation> positionsactedupon, Color color): base(action, actorcombatant, positionsactedupon, color)
    {
        if (action is Attack attack)
            Attack = attack;
        else
            throw new ArgumentException("AttackAct action must be an Attack");
    }
    public void RotateAttack(CharacterDirection direction)
    {
        for(int i = 0; i < TileNumber; i++)
            TilesActedUpon[i] = Attack.ActionPattern.RotatePattern(direction)[i] + Actor.TileLocation;
        UpdateRectangles();
    }
}