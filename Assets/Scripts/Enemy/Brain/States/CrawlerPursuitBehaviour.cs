using UnityEngine;

/// <summary>
/// Pursuit behaviour for crawler enemies. Currently returns PursuitUtility.GetAttackTargetOffset(brain), same as GroundPursuitBehaviour.
/// </summary>
public class CrawlerPursuitBehaviour : IPursuitBehaviour
{
    public Vector3 GetPursuitTarget(EnemyBrain brain)
    {
        return PursuitUtility.GetAttackTargetOffset(brain);
    }
}
