using UnityEngine;
/// <summary>
/// Shared helper for pursuit behaviours.
/// </summary>
public static class PursuitUtility
{
    /// <summary>
    /// Returns a point on the line from the player towards the enemy, at distance (brain.AttackDistance - brain.AttackOffset) from the player.
    /// Used as the chase destination so the enemy stops at attack range instead of on top of the player.
    /// </summary>
    public static Vector3 GetAttackTargetOffset(EnemyBrain brain)
    {
        var dir = brain.transform.position - brain.player.transform.position;
        dir.Normalize();
        var offset = brain.AttackDistance - brain.AttackOffset;
        var desiredPoint = brain.player.transform.position + dir * offset;
        return desiredPoint;
    }
}
