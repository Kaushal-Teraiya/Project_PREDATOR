using UnityEngine;
/// <summary>
/// Enemy stands still playing the Idle animation for a random 1.5 to 3.5 seconds, then switches to WanderState.
/// Other brain logic (stimulus, vision) can interrupt it earlier.
/// </summary>
public class IdleState : IEnemyState
{
    private EnemyBrain brain;
    private float idleTimer;
    private float idleDuration;
    public IdleState(EnemyBrain brain)
    {
        this.brain = brain;
    }
    public void OnEnter()
    {
        idleTimer = 0f;
        idleDuration = Random.Range(1.5f, 3.5f);
        brain.EnemyMovement.SetMovementMode(EnemyMovement.MovementMode.Idle);
//        Debug.Log("[idleState] Idle State started.");
    }
    public void Tick()
    {
        var Enemy = brain.EnemyMovement;
        Enemy.RequestAnimation(new AnimationIntent(AnimationType.Idle , 10));
        idleTimer += Time.deltaTime;
        if (idleTimer >= idleDuration)
        {
//            Debug.Log("[IdleState] Entering WanderState");
            brain.SwitchState(brain.WanderState);
        }
    }
    public void OnExit()
    {

    }
}

