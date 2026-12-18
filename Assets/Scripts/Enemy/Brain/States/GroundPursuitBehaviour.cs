using UnityEngine;

/// <summary>
/// Pursuit behaviour for ground enemies. Returns PursuitUtility.GetAttackTargetOffset(brain).
/// </summary>
public class GroundPursuitBehaviour : IPursuitBehaviour
{
    public Vector3 GetPursuitTarget(EnemyBrain brain)
    {
        return PursuitUtility.GetAttackTargetOffset(brain);
    }
}
