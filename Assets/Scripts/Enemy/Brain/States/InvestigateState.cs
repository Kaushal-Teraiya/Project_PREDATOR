
using UnityEngine;

/// <summary>
/// Enemy walks to a point (areaCenter) set beforehand by SetAreaCenter_AreaRadius, facing its movement direction.
/// Sets hasReachedDestination once within areaRadius; EnemyBrain checks that flag and switches to SearchState.
/// </summary>
public class InvestigateState : IEnemyState
{
    private EnemyBrain brain;
    public bool hasReachedDestination { get; private set; }
    private Vector3 areaCenter;
    private float areaRadius;

    /// <summary>
    /// Stores the point to walk to and how close counts as arrived. Called by EnemyBrain before it switches into this state.
    /// </summary>
    public void SetAreaCenter_AreaRadius(Vector3 _areaCenter, float _areaRadius)
    {
        areaCenter = _areaCenter;
        areaRadius = _areaRadius;
    }

    public InvestigateState(EnemyBrain brain)
    {
        this.brain = brain;
    }

    public void OnEnter()
    {
        brain.EnemyMovement.SetMovementMode(EnemyMovement.MovementMode.Investigate);
        hasReachedDestination = false;
//        Debug.Log("investigation starts");
        brain.EnemyMovement.RotationIntent(EnemyMovement.RotationPriority.State, areaCenter);
    }

    /// <summary>
    /// Moves towards areaCenter with MoveTo, rotates to face the movement direction, requests the Walk animation,
    /// and sets hasReachedDestination when within areaRadius of areaCenter.
    /// </summary>
    public void Tick()
    {
        var Enemy = brain.EnemyMovement;
        Enemy.MoveTo(areaCenter);
        Vector3 moveDir = Enemy.GetMovementDirection();

        if (moveDir.sqrMagnitude > 0.001f)
        {
            Enemy.RotationIntent(EnemyMovement.RotationPriority.State, brain.transform.position + moveDir);
        }
        //   Enemy.RotationIntent(EnemyMovement.RotationPriority.State, areaCenter);
        Enemy.RequestAnimation(new AnimationIntent(AnimationType.Walk, 20));
        float distance = Vector3.Distance(Enemy.transform.position, areaCenter);
        if (distance <= areaRadius)
        {
            hasReachedDestination = true;
        }
    }
    public void OnExit()
    {
//        Debug.Log("investigation exits");
        brain.EnemyMovement.ClearRotationIntent();
        // brain.enemyMovement.Stop();
    }
}
