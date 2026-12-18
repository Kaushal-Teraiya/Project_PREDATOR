using UnityEngine;
// using UnityEngine.AI;

/// <summary>
/// Enemy runs after the player. OnEnter sets Chase movement mode, marks the brain as chasing, turns player avoidance off and calls brain.InitializeChase;
/// if brain.shouldPauseOnChaseStart it first waits 2 seconds facing the player.
/// </summary>
public class ChaseState : IEnemyState
{
    private EnemyBrain brain;
    private float chasePauseTime = 2f;
    public ChaseState(EnemyBrain brain)
    {
        this.brain = brain;
    }
    // private float chaseTimer;


    public void OnEnter()
    {
        brain.EnemyMovement.SetPlayerAvoidance(false);
        //        Debug.Log("Entered Chase");
        brain.SetCurrentlyChasing(true);
      
        //  lockedChasePoint = brain.chaseTargetPosition;
        brain.EnemyMovement.SetMovementMode(EnemyMovement.MovementMode.Chase);
        if (brain.shouldPauseOnChaseStart)
        {
            chasePauseTime = 2f;
            brain.SetChasePause(false);
        }
        else
        {
            chasePauseTime = 0f;
        }
        brain.InitializeChase();
        //enemy speed change intent will be set here and movement mode emum will set the speeds inside the enemyMovement 
    }
    /// <summary>
    /// After the pause, moves to brain.pursuitBehaviour.GetPursuitTarget while vision says Chase; if the player was recently seen but not fully lost,
    /// moves to brain.chaseTargetPosition (last known position); if brain.isEndingChase, goes there and calls brain.EndChase on arrival (which leads to InvestigateState).
    /// EnemyBrain switches to CombatState from here when conditions for attacking are met.
    /// </summary>
    public void Tick()
    {
        var Enemy = brain.EnemyMovement;
        chasePauseTime -= Time.deltaTime;

        if (chasePauseTime > 0)
        {
            Enemy.RotationIntent(EnemyMovement.RotationPriority.State, brain.player.transform.position);
            return;
        }

        var desiredPoint = brain.pursuitBehaviour.GetPursuitTarget(brain);

        var distanceToPlayer = Vector3.Distance(brain.transform.position, brain.player.transform.position);
        var directionToPlayer = brain.player.transform.position - brain.transform.position;
        var dot = Vector3.Dot(brain.transform.forward.normalized, directionToPlayer.normalized);

        if (brain.CheckVisibilityResult(VisionSensor.visibilityResult.Chase))
        {
            Enemy.MoveTo(desiredPoint);
            Enemy.ClearRotationIntent();
        }
        else if (brain.WasRecentlyChasing() && !brain.CheckVisibilityResult(VisionSensor.visibilityResult.None))//visibility is not none => was the second condition
        {
            // Debug.Log("[ChaseState] Both conditions true");
            Enemy.MoveTo(brain.chaseTargetPosition);
            Enemy.ClearRotationIntent();
        }
        else if (brain.isEndingChase)
        {
            //Debug.Log("is ending chaseeeeeee");
            Enemy.MoveTo(brain.chaseTargetPosition);
            Enemy.ClearRotationIntent();
            if (brain.HasReachedThePosition(brain.chaseTargetPosition, brain.ChaseTargetArrivalRadius))
            {
                brain.EndChase(brain.chaseTargetPosition);
            }
        }

        Enemy.RequestAnimation(new AnimationIntent(AnimationType.Run, 40));
    }

    /// <summary>
    /// Clears the chasing flag and turns player avoidance back on.
    /// </summary>
    public void OnExit()
    {
        brain.SetCurrentlyChasing(false);
        brain.EnemyMovement.SetPlayerAvoidance(true);
    }
}
