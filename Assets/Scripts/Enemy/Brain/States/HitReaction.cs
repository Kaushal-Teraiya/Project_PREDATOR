using UnityEngine;

/// <summary>
/// Placeholder state for reacting to being hit. OnEnter, Tick and OnExit are empty.
/// </summary>
public class HitReaction : IEnemyState
{
    private EnemyBrain brain;
    public HitReaction(EnemyBrain brain)
    {
        this.brain = brain;
    }

    public void OnEnter()
    {
        
    }

    public void Tick()
    {
        
    }

    public void OnExit()
    {
        
    }
}
