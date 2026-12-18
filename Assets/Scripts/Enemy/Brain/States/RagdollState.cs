// using NUnit.Framework.Internal;
using UnityEngine;

/// <summary>
/// Placeholder state. OnEnter, Tick and OnExit are empty.
/// </summary>
public class RagdollState : IEnemyState
{
    private EnemyBrain brain;

    public RagdollState(EnemyBrain brain)
    {
        this.brain = brain;
    }

    public void OnEnter() { }
    public void Tick() { }
    public void OnExit() { }
}
