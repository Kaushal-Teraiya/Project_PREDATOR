/// <summary>
/// Implemented by the player so VisionSensor can ask how visible the player is.
/// Provides GetVisibility(), BaseVisibility and IsInDarkEnvironment.
/// </summary>
public interface IVisibilityProvider
{
    float GetVisibility();
    float BaseVisibility { get; }
    bool IsInDarkEnvironment { get; }
}