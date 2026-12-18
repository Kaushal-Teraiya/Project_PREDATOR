using UnityEngine;

/// <summary>
/// Decides where an enemy should run to while chasing. ChaseState calls GetPursuitTarget(brain) via brain.pursuitBehaviour.
/// </summary>
public interface IPursuitBehaviour
{
    public Vector3 GetPursuitTarget(EnemyBrain brain);
}
