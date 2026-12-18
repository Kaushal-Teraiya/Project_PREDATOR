using UnityEngine;
/// <summary>
/// Combat style that alternates attacking with repositioning. Moves to RepositionState when the target is obstructed, outside the effective band range, or a fresh reposition is needed (Far band); otherwise attacks.
/// </summary>
public class AttackRepositionStyle : ICombatStyle
{
    private EnemyBrain brain;
    private bool needsFreshReposition;

    public AttackRepositionStyle(EnemyBrain brain)
    {
        this.brain = brain;
    }

    /// <summary>
    /// Sets needsFreshReposition when the current combat band is Far.
    /// </summary>
    public void Enter()
    {
        // Debug.Log("[AttackReposition Style ENTER]");
        //brain.SelectNextBand();
        needsFreshReposition = brain.GetCurrentCombatBand() == EnemyBrain.CombatBand.Far;
    }

    /// <summary>
    /// Switches to RepositionState if NeedToReposition returns true, otherwise to AttackState.
    /// </summary>
    public void ExecuteOneShotDecesion()
    {
        if (NeedToReposition())
        {
            brain.SwitchState(brain.RepositionState);
            return;
        }

        brain.SwitchState(brain.AttackState);
    }

    /// <summary>
    /// Only applies on the Ground surface. True if a fresh reposition is pending, if a raycast to the player hits an obstacle on ObstacleMaskForReposition,
    /// or if the distance is outside the effective band range (plus tolerance) and not already committed to repositioning.
    /// </summary>
    private bool NeedToReposition()
    {
        var enemy = brain.EnemyMovement;

        if (!enemy.IsCurrentMovementSurface(EnemyMovement.MovementSurface.Ground))
        {
            return false;
        }

        if (needsFreshReposition)
            return true;

        float distance = Vector3.Distance(
            brain.transform.position,
            brain.player.transform.position);

        Vector3 normalizedDirection =
            (brain.player.transform.position - brain.transform.position).normalized;

        float maxDistance = distance;
        Vector3 rayOrigin = brain.transform.position + Vector3.up * 1.5f;

        RaycastHit[] hits = Physics.RaycastAll(
            rayOrigin,
            normalizedDirection,
            maxDistance,
            brain.ObstacleMaskForReposition,
            QueryTriggerInteraction.Ignore);

        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (var hit in hits)
        {
            if (hit.collider.transform.root == brain.transform)
                continue;

            if (hit.collider.transform.root == brain.player.transform)
                break;

            // Debug.Log("[AttackRepositionStyle] Obstacle: " + hit.collider.name);
            return true;
        }

        var band = brain.GetEffectiveBandRange(brain.CurrentAttackProfile);
        float tolerance = (band.y - band.x) * 0.25f;

        bool outsideBand = distance < band.x - tolerance || distance > band.y + tolerance;

        return outsideBand && !brain.IsCommitedToReposition;
    }

    /// <summary>
    /// After an attack: clears the reposition commitment and selects the next band. Far band goes to RepositionState; otherwise a 50% roll
    /// chooses attack/chase by AttackRegisterDistance, or chase/reposition by distance versus FarAttackAsset.maxRange * 1.5.
    /// </summary>
    public void HandleAttackEnd()
    {
        // Debug.Log("Attack Reposition Style");
        brain.SetIsCommitedToReposition(false);
        brain.SelectNextBand();

        if (brain.GetCurrentCombatBand() == EnemyBrain.CombatBand.Far)
        {
            needsFreshReposition = true;
            brain.SwitchState(brain.RepositionState);
            return;
        }
        
        float distance = Vector3.Distance(brain.transform.position, brain.player.transform.position);
        var value = Random.value;
        if (value < 0.5f)
        {
            if (distance <= brain.AttackRegisterDistance)
            {
                //StartNewAttack();
                brain.SwitchState(brain.AttackState);
            }
            else
            {
                //MAKE SURE TO CHECK VISIBILITY RESULT BEFORE TRANSITIONING TO ANY STATE BECAUSE WE HAVE TO TAKE DARKNESS IN ACCOUNT AS WELL.
                brain.SwitchState(brain.ChaseState);
            }
        }
        else
        {
            if (distance > brain.FarAttackAsset.maxRange * 1.5f)
            {
                //MAKE SURE TO CHECK VISIBILITY RESULT BEFORE TRANSITIONING TO ANY STATE BECAUSE WE HAVE TO TAKE DARKNESS IN ACCOUNT AS WELL.
                brain.SwitchState(brain.ChaseState);
            }
            else
            {
                brain.SwitchState(brain.RepositionState);
            }

        }
    }

    public void Exit()
    {
        // Debug.Log("[AttackReposition Style EXIT]");
    }

    public void Tick()
    {
        // Debug.Log("[AttackReposition Style TICK]");
    }

    /// <summary>
    /// Clears needsFreshReposition.
    /// </summary>
    public void OnRepositionComplete()
    {
        needsFreshReposition = false;
    }
    /// <summary>
    /// Calls brain.SelectNextBand to pick the first band.
    /// </summary>
    public void PrepareInitialDecision()
    {
        brain.SelectNextBand();
    }
}
