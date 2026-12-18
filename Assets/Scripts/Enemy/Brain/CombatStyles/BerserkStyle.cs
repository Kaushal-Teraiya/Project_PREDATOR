using UnityEngine;

/// <summary>
/// Combat style that attacks if within AttackRegisterDistance, otherwise chases. Picks only Close or Mid bands via SelectCloseOrMidBand.
/// </summary>
public class BerserkStyle : ICombatStyle
{
    private EnemyBrain brain;

    public BerserkStyle(EnemyBrain brain)
    {
        this.brain = brain;
    }
    public void Enter()
    {
        // Debug.Log("[Berserk Style ENTER]");

        // brain.SetAttackRegisterDistance(brain.CloseAttackAsset);
    }

    /// <summary>
    /// Switches to AttackState if within AttackRegisterDistance of the player, otherwise to ChaseState.
    /// </summary>
    public void ExecuteOneShotDecesion()
    {
        // Debug.Log("[Berserk Style OneShot]");
        // Debug.Log("Berserk style");
        //brain.SelectCloseOrMidBand();
        float distance = Vector3.Distance(brain.transform.position, brain.player.transform.position);
        if (distance <= brain.AttackRegisterDistance)
        {
            brain.SwitchState(brain.AttackState);
        }
        else
        {
            brain.SwitchState(brain.ChaseState);
        }
    }

    /// <summary>
    /// Picks a new Close or Mid band, then switches to AttackState if within AttackRegisterDistance, otherwise ChaseState.
    /// </summary>
    public void HandleAttackEnd()
    {
        // Debug.Log("Berserk style");
        brain.SelectCloseOrMidBand();
        float distance = Vector3.Distance(brain.transform.position, brain.player.transform.position);
        if (distance <= brain.AttackRegisterDistance)
        {
            brain.SwitchState(brain.AttackState);
        }
        else
        {
            brain.SwitchState(brain.ChaseState);
        }
    }

    public void Exit()
    {
        // Debug.Log("[Berserk Style EXIT]");
    }

    public void Tick()
    {
        // Debug.Log("[Berserk Style TICK]");
    }

    /// <summary>
    /// Calls brain.SelectCloseOrMidBand.
    /// </summary>
    public void PrepareInitialDecision()
    {
        brain.SelectCloseOrMidBand();
    }

}
