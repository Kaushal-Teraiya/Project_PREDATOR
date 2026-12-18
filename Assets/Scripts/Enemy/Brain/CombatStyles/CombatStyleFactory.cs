using System;
using UnityEngine;

/// <summary>
/// Builds the ICombatStyle that matches an EnemyBrain.CombatStyleType. Called from EnemyBrain.Start.
/// </summary>
public static class CombatStyleFactory
{
    /// <summary>
    /// Returns a new AttackRepositionStyle, BerserkStyle or CirclingStyle for the given type.
    /// </summary>
    public static ICombatStyle Create(EnemyBrain.CombatStyleType combatStyleType, EnemyBrain brain)
    {
        switch (combatStyleType)
        {
            case EnemyBrain.CombatStyleType.AttackReposition:
                return new AttackRepositionStyle(brain);
            case EnemyBrain.CombatStyleType.Berserk:
                return new BerserkStyle(brain);
            case EnemyBrain.CombatStyleType.Circling:
                return new CirclingStyle(brain);
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}
