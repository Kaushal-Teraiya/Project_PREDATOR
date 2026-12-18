using UnityEngine;
/// <summary>
/// Thin wrapper that hands control to brain.CurrentCombatStyle. OnEnter calls the style's Enter then ExecuteOneShotDecesion,
/// Tick calls the style's Tick, OnExit calls its Exit. EnemyBrain enters it from ChaseState when the enemy is in its combat band, off cooldown and facing the player.
/// </summary>
public class CombatState : IEnemyState
{
    private EnemyBrain brain;

    public CombatState(EnemyBrain brain)
    {
        this.brain = brain;
    }
    public void OnEnter()
    {
        // Debug.Log("Combat ENTER");
        brain.CurrentCombatStyle.Enter();
        brain.CurrentCombatStyle.ExecuteOneShotDecesion();
    }

    public void Tick()
    {
        brain.CurrentCombatStyle.Tick();
    }

    public void OnExit()
    {
        //combat state can exit when u hit a zombie check function "EnableSpeed()" inside EnemyHealth.cs
        brain.CurrentCombatStyle.Exit();
    }
}
