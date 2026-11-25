// using System;
// using POCLibrary.Combat.Actions;
// using POCLibrary.Combat.Enums;
// using POCLibrary.Combat.Contracts;
// using POCLibrary.Combat.Stats;

// namespace POCLibrary.Combat.Logic;


// public delegate void OnAttackEventHandler<AttackEventArgs>(IActor sender, AttackEventArgs e);
// public class AttackEventArgs : EventArgs
// {
//     public string Message {get; init; }
//     public Act Attack {get; init; }
// }

// public interface IActor
// {
//     CharacterDirection ActorDirection {get; set; }
//     Stat[] AttackStats {get;}
//     Stat[] DefenseStats {get;}
//     void DoAttack(Act attack);
// }


