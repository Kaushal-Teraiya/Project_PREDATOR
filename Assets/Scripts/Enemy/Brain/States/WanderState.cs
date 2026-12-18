// using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Enemy patrols between WayPoints from brain._WayPointManager. It picks a random free waypoint within brain._WayPointCollectionRadius (not the last one),
/// walks to it, claims it, waits 1 to 2 seconds playing Idle, releases it and picks another. Switches to IdleState if no free waypoint exists.
/// </summary>
public class WanderState : IEnemyState
{
    private EnemyBrain brain;
    private float arrivalRadius = 1.5f;
    private bool isWaiting;
    private float waitDuration;
    private float waitTimer;
    private WayPoint currentTarget;
    private WayPoint lastTarget;
    private WayPointManager wayPointManager;
    //private List<WayPoint> wayPointsList = new List<WayPoint>();

    public WanderState(EnemyBrain brain)
    {
        this.brain = brain;
        wayPointManager = brain._WayPointManager;
    }
    public void OnEnter()
    {
//        Debug.Log("[WanderState] Entered Wander State.");
        brain.EnemyMovement.SetMovementMode(EnemyMovement.MovementMode.Wander);
        brain.InitializeWanderState();
        PickNewTarget();

    }
    /// <summary>
    /// Walks to currentTarget. Drops the target if another enemy claimed it. On arrival tries TryClaimWayPoint; if it succeeds it waits (isWaiting),
    /// afterwards it releases the waypoint and calls PickNewTarget. If the claim fails it picks a new target.
    /// </summary>
    public void Tick()
    {
        var Enemy = brain.EnemyMovement;
        Enemy.RequestAnimation(new AnimationIntent(AnimationType.Walk, 20));

        if (currentTarget == null)
        {
            PickNewTarget();
            return;
        }

        if (!isWaiting && currentTarget != null && currentTarget.IsClaimedByOther(brain))
        {
            // Debug.Log($"{brain.name} abandoned {currentTarget.name}");
            currentTarget = null;
            return;
        }

        if (isWaiting)   //pause for a while then increment index
        {
            waitTimer += Time.deltaTime;
            brain.EnemyMovement.RequestAnimation(new AnimationIntent(AnimationType.Idle, 60));
            if (waitTimer >= waitDuration)
            {
                isWaiting = false;
                waitTimer = 0f;

                lastTarget = currentTarget;
                currentTarget.ReleaseWayPoint(brain);
                currentTarget = null;

                PickNewTarget();
            }

            return;
        }

        if (currentTarget != null)
        {
            brain.EnemyMovement.MoveTo(currentTarget.transform.position);
        }

        if (HasReachedWaypoint(currentTarget))
        {
            if (currentTarget.TryClaimWayPoint(brain))
            {
                isWaiting = true;
                waitTimer = 0f;
                waitDuration = Random.Range(1f, 2f);
                // Debug.Log($"{brain.name} claimed {currentTarget.name}");
            }
            else
            {
                currentTarget = null;
            }
        }

    }
    /// <summary>
    /// Releases the currently targeted waypoint, if any, and resets the animation intent.
    /// </summary>
    public void OnExit()
    {
        if (currentTarget != null)
        {
            currentTarget.ReleaseWayPoint(brain);
            brain.EnemyMovement.ResetAnimationIntent();
            currentTarget = null;
        }
    }

    /// <summary>
    /// Chooses a random free waypoint from wayPointManager.GetFreeInRadius, excluding lastTarget. Switches to IdleState if the list is empty.
    /// </summary>
    private void PickNewTarget()
    {
        if (wayPointManager == null)
        {
            return;
        }
        var wayPointList = wayPointManager.GetFreeInRadius(brain.transform.position, brain._WayPointCollectionRadius);

        if (lastTarget != null)
        {
            wayPointList.Remove(lastTarget);
        }

        if (wayPointList.Count == 0)
        {
            // Debug.Log($"{brain.name} found NO free waypoints.");
            brain.SwitchState(brain.IdleState);
            return;
        }

        var randomIndex = Random.Range(0, wayPointList.Count);
        currentTarget = wayPointList[randomIndex];
        //        Debug.Log($"{brain.name} picked {currentTarget.name}");
        //  brain.enemyMovement.RotationIntent(EnemyMovement.RotationPriority.State, currentTarget.transform.position);
        lastTarget = null;
    }

    private bool HasReachedWaypoint(WayPoint _wayPoint)
    {
        Vector3 toTarget = _wayPoint.transform.position - brain.transform.position;
        toTarget.y = 0f;
        //  Debug.Log("[WanderState] WayPoint Reached.");
        bool status = toTarget.sqrMagnitude <= arrivalRadius * arrivalRadius;
        //        Debug.Log("[WanderState] Status :" + status);
        return status;
    }

}


