using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Ground-based movement: NavMesh pathing + ground-plane rotation.
/// Owns only ground-algorithm state (path, corner index, repath timer, last movement dir).
/// Everything shared (speed, rotation intent, config) is read back through the owner.
/// </summary>
/// 
/// 13th Aug 2026 Refactored Enemy Movement into Ground & Arbitrary Surface Specific Logic.
public class GroundMovement : IMovementLogic
{
    private readonly EnemyMovement owner;
    private readonly Transform transform;
    private readonly NavMeshAgent agent;
    private readonly AvoidanceSteering avoidance;

    private readonly NavMeshPath currentPath = new NavMeshPath();
    private int currentCornerIndex;
    private float repathTimer;

    public Vector3 LastMovementDir { get; private set; }

    public GroundMovement(EnemyMovement owner, Transform transform, NavMeshAgent agent, AvoidanceSteering avoidance)
    {
        this.owner = owner;
        this.transform = transform;
        this.agent = agent;
        this.avoidance = avoidance;
    }

    /// <summary>
    /// Moves along the NavMesh path to the destination. Recovers onto the NavMesh if off it, repaths every
    /// owner.RepathInterval, follows path corners, uses AvoidanceSteering's override direction when present,
    /// moves the transform by owner.CurrentSpeed and snaps it back onto the NavMesh. Stores LastMovementDir.
    /// </summary>
    public void MoveTo(Vector3 destination)
    {
        Debug.DrawRay(transform.position, transform.forward * 2f, Color.red);

        if (!agent.enabled)
            return;

        if (!agent.isOnNavMesh)
        {
            bool recovered = TryRecoverToNavMesh();

            // Debug.Log($"OFF NAVMESH | Position: {transform.position} | Recovery: {recovered} | OnNavMesh: {agent.isOnNavMesh}");

            if (!recovered)
                return;
        }

        repathTimer -= Time.deltaTime;

        if (!TryGetReachableGroundTarget(destination, out destination))
            return;

        if (repathTimer <= 0f)
        {
            if (agent.CalculatePath(destination, currentPath))
            {
                if (currentPath.status == NavMeshPathStatus.PathComplete)
                {
                    currentCornerIndex = 0;
                }
            }
            repathTimer = owner.RepathInterval;
        }

        if (currentPath.corners.Length > 0)
        {
            if (currentCornerIndex >= currentPath.corners.Length)
            {
                return;
            }

            destination = currentPath.corners[currentCornerIndex];

            if (Vector3.Distance(transform.position, destination) < 0.3f)
            {
                currentCornerIndex++;
            }
        }

        Vector3 direction = destination - transform.position;
        direction.y = 0f;
        Vector3 normalizedDirection = direction.normalized;

        if (avoidance != null)
        {
            avoidance.SetRotationPermission(owner.CanRotate);
        }

        Vector3 movementDir;

        if (avoidance != null && avoidance.HasOverrideDirection(out Vector3 overrideDir))
        {
            movementDir = overrideDir;
        }
        else
        {
            movementDir = normalizedDirection;
        }

        movementDir.Normalize();

        if (movementDir.sqrMagnitude > 0.0001f)
        {
            LastMovementDir = movementDir.normalized;
        }

        movementDir = movementDir.normalized;

        transform.position += movementDir * owner.CurrentSpeed * Time.deltaTime;
        // agent.Warp(transform.position);

        if (NavMesh.SamplePosition(transform.position, out NavMeshHit groundHit, 1f, NavMesh.AllAreas))
        {
            transform.position = groundHit.position;
        }

        Debug.DrawRay(transform.position, movementDir * 2f, Color.cyan);
    }

    /// <summary>
    /// Ground rotation. While avoiding it turns toward LastMovementDir. Otherwise, if EnemyMovement has a rotation
    /// intent it turns toward that target (RotateTowardsIntent). With no intent it turns toward LastMovementDir
    /// and clears the intent. Also updates the TurnAmount animator value.
    /// </summary>
    public void Rotate()
    {
        Quaternion beforeRotation = transform.rotation;

        if (avoidance != null && avoidance.IsAvoiding())
        {
            if (LastMovementDir.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(LastMovementDir);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    owner.RotationSpeed * Time.deltaTime
                );
            }
            UpdateRotationAnimation(beforeRotation);
            return;
        }

        if (owner.CurrentRotationPriority != EnemyMovement.RotationPriority.None)
        {
            RotateTowardsIntent();
            UpdateRotationAnimation(beforeRotation);
            return;
        }

        if (LastMovementDir.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(LastMovementDir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, owner.RotationSpeed * Time.deltaTime);
        }

        UpdateRotationAnimation(beforeRotation);
        owner.ClearRotationIntent();
    }

    /// <summary>
    /// Rotates toward owner.CurrentRotationTargetPosition at owner.RotationSpeed, if rotation is allowed and an intent exists.
    /// </summary>
    private bool RotateTowardsIntent()
    {
        if (!owner.CanRotate)
        {
            // Debug.Log("Rotation blocked by canRotate");
            return false;
        }

        if (owner.CurrentRotationPriority == EnemyMovement.RotationPriority.None)
        {
            return false;
        }

        Vector3 direction = owner.CurrentRotationTargetPosition - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return false; // already on the target: LookRotation needs a direction
        Quaternion targetRotation = Quaternion.LookRotation(direction.normalized);

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, owner.RotationSpeed * Time.deltaTime);
        float angle = Quaternion.Angle(transform.rotation, targetRotation);
        bool rotationComplete = angle <= owner.RotationThreshold;

        // NOTE: preserved as-is from the original — rotationComplete is computed but the
        // function always returns false, same as before the split. Flagging in case that
        // was meant to gate ClearRotationIntent() and got lost somewhere along the way.
        return false;
    }

    /// <summary>
    /// Sets the animator's TurnAmount (via owner.Animator_SetFloat) from the angle turned this frame, normalised to -1..1 over 45 degrees.
    /// </summary>
    private void UpdateRotationAnimation(Quaternion previousRotation)
    {
        float angleDelta = Quaternion.Angle(previousRotation, transform.rotation);
        if (angleDelta < 0.2f)
        {
            owner.Animator_SetFloat("TurnAmount", 0f);
            return;
        }

        float signedAngle = Vector3.SignedAngle(previousRotation * Vector3.forward, transform.forward, Vector3.up);
        float normalizedTurn = Mathf.Clamp(signedAngle / 45f, -1f, 1f);
        owner.Animator_SetFloat("TurnAmount", normalizedTurn);
    }

    /// <summary>
    /// Samples the nearest NavMesh position within 10 units and warps the agent there. Used by MoveTo when the agent is off the NavMesh.
    /// </summary>
    private bool TryRecoverToNavMesh()
    {
        NavMeshQueryFilter filter = new NavMeshQueryFilter
        {
            agentTypeID = agent.agentTypeID,
            areaMask = agent.areaMask
        };

        if (!NavMesh.SamplePosition(
            transform.position,
            out NavMeshHit hit,
            10f,
            filter))
        {
            return false;
        }

        agent.Warp(hit.position);

        if (!agent.isOnNavMesh)
        {
            agent.enabled = false;
            transform.position = hit.position;
            agent.enabled = true;
        }

        return agent.isOnNavMesh;
    }

    /// <summary>
    /// Snaps the target onto the NavMesh and checks that a complete path to it exists. Returns false if not.
    /// </summary>
    private bool TryGetReachableGroundTarget(Vector3 target, out Vector3 reachableTarget)
    {
        reachableTarget = transform.position;

        Vector3 searchPosition = target;
        searchPosition.y = transform.position.y;

        if (!NavMesh.SamplePosition(searchPosition, out NavMeshHit hit, 20f, agent.areaMask))
            return false;

        NavMeshPath path = new NavMeshPath();

        if (!agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete)
            return false;

        reachableTarget = hit.position;
        return true;
    }

    /// <summary>
    /// Clears the stored path corners and repath timer so the next MoveTo calculates a new path immediately.
    /// </summary>
    public void InvalidatePath()
    {
        currentPath.ClearCorners();
        currentCornerIndex = 0;
        repathTimer = 0f;
    }
}
