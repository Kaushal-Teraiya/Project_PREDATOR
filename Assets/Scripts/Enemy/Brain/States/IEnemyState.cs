using UnityEngine;

/// <summary>
/// Contract for every enemy brain state. EnemyBrain.SwitchState calls OnExit on the old state, then OnEnter on the new one,
/// and calls Tick on the current state every frame.
/// </summary>
public interface IEnemyState
{
    void OnEnter();
    void Tick();
    void OnExit();
}