using UnityEngine;

/// <summary>
/// Common interface for a movement algorithm. EnemyMovement keeps one as currentMovementLogic
/// and swaps it between GroundMovement and SurfaceTraversalMovement in SetCurrentMovementSurface.
/// </summary>
public interface IMovementLogic
{
    void MoveTo(Vector3 destination);
    void Rotate();
}
