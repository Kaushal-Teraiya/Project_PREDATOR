using UnityEngine;

/// <summary>
/// Contract for a combat style that CombatState delegates to through brain.CurrentCombatStyle.
/// PrepareInitialDecision is called by EnemyBrain before chasing; Enter, ExecuteOneShotDecesion, Tick and Exit are driven by CombatState;
/// HandleAttackEnd is called from AttackState.HandleAttackEnd.
/// </summary>
public interface ICombatStyle
{
    void PrepareInitialDecision();
    void ExecuteOneShotDecesion();
    void Enter();
    void Tick();
    void HandleAttackEnd();
    void Exit();
}
