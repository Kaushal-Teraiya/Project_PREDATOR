// using TMPro;
using UnityEngine;

/// <summary>
/// Combat style that orbits the player at a fixed radius (circlingRadius) at orbitingSpeed degrees per second instead of attacking directly.
/// </summary>
public class CirclingStyle : ICombatStyle
{
    private float circlingRadius = 15f;
    private float orbitingSpeed = 50f;
    private Vector3 currentPosition;
    private EnemyBrain brain;
    private float orbitAngle;

    public CirclingStyle(EnemyBrain brain)
    {
        this.brain = brain;
    }
    /// <summary>
    /// Sets movement mode to Chase, disables player avoidance, and starts the orbit angle from the enemy's current offset to the player.
    /// </summary>
    public void Enter()
    {
        // Debug.Log("Circling state entered");

        brain.EnemyMovement.SetMovementMode(
            EnemyMovement.MovementMode.Chase);

        brain.EnemyMovement.SetPlayerAvoidance(false);

        Vector3 offset =
            brain.transform.position -
            brain.player.transform.position;

        orbitAngle = Mathf.Atan2(offset.z, offset.x) * Mathf.Rad2Deg;
    }

    public void ExecuteOneShotDecesion()
    {
        // Debug.Log("[CirclingStyle] One Shot Executed.");
    }

    /// <summary>
    /// Switches back to CombatState.
    /// </summary>
    public void HandleAttackEnd()
    {
        // Debug.Log("[CirclingStyle] Handling Attack End");
        brain.SwitchState(brain.CombatState);
    }

    public void Exit()
    {
        // Debug.Log("Exited Circling Style");
    }

    /// <summary>
    /// Requests the Run animation, advances orbitAngle, and moves toward the point on the circle around the player while rotating toward it.
    /// </summary>
    public void Tick()
    {
        brain.EnemyMovement.RequestAnimation(new AnimationIntent(AnimationType.Run, 50));

        Vector3 center = brain.player.transform.position;

        // Move around the player by advancing our orbit angle.
        orbitAngle -= orbitingSpeed * Time.deltaTime;

        float radians = orbitAngle * Mathf.Deg2Rad;

        Vector3 targetPosition = center + new Vector3(Mathf.Cos(radians) * circlingRadius, 0f, Mathf.Sin(radians) * circlingRadius);

        brain.EnemyMovement.RotationIntent(EnemyMovement.RotationPriority.Proximity, targetPosition);
        brain.EnemyMovement.MoveTo(targetPosition);
    }

    /// <summary>
    /// Calls brain.SelectNextBand.
    /// </summary>
    public void PrepareInitialDecision()
    {
        brain.SelectNextBand();
    }
}
