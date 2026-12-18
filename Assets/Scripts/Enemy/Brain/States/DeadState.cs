using UnityEngine;

/// <summary>
/// Enemy is dead. OnEnter stops movement, disables rotation, proximity, perception and the capsule collider, clears the chasing flag,
/// then calls EnableRagdoll. Tick does nothing and nothing exits it. Entered from EnemyBrain when the enemy dies.
/// </summary>
public class DeadState : IEnemyState
{

    private EnemyBrain brain;
    public DeadState(EnemyBrain brain)
    {
        this.brain = brain;
    }
    public void OnEnter()
    {
        var Enemy = brain.EnemyMovement;
        Enemy.Stop();
        Enemy.ClearRotationIntent();
        Enemy.SetRotationPermission(false);
        Enemy.SetMovementMode(EnemyMovement.MovementMode.Idle);
        Enemy.DisableProximity();
        brain.SetCurrentlyChasing(false);
        brain.DisablePerception();
        brain.GetComponentInChildren<CapsuleCollider>().enabled = false;
        // 
        if (Random.value <= 1f)
        {
            EnableRagdoll();
        }
        else
        {
            brain.EnemyMovement.Animator_ResetTrigger("Hit");
            brain.EnemyMovement.Animator_SetTrigger("IsDead");
        }
        //Enable Ragdoll here
    }

    public void Tick()
    {

    }

    public void OnExit() { }

    /// <summary>
    /// Enables the full ragdoll via brain.ragdollController.EnableFullRagdoll, pushed away from the player with force brain.LastHitForce.
    /// If there is no ragdollController it triggers the Animator trigger IsDead instead.
    /// </summary>
    public void EnableRagdoll()
    {
        if (brain.ragdollController == null)
        {
            // Debug.Log("[DeadState] Ragdoll controller is null");
            brain.EnemyMovement.Animator_SetTrigger("IsDead");
            return;
        }
        Vector3 testDirection =
          (brain.transform.position - brain.player.transform.position).normalized;
        brain.ragdollController.EnableFullRagdoll(testDirection, brain.LastHitForce);
    }
}
