/// <summary>
/// Read-only view of the player's movement state used by VisionSensor.
/// Exposes IsPerformingAction and LastMovementDirection.
/// </summary>
public interface IPlayerMovement
{
    bool IsPerformingAction { get; }
    UnityEngine.Vector3 LastMovementDirection { get; }
}