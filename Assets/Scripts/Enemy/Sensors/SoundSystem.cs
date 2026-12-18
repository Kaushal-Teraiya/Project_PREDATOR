/// <summary>
/// Static registry of every enabled SoundSensor.
/// SoundSensor registers itself in OnEnable and unregisters in OnDisable.
/// </summary>
public static class SoundSystem
{
    private static readonly System.Collections.Generic.HashSet<SoundSensor> listeners = new();

    public static void Register(SoundSensor sensor) => listeners.Add(sensor);
    public static void Unregister(SoundSensor sensor) => listeners.Remove(sensor);

    /// <summary>
    /// Broadcasts a SoundEvent to all registered SoundSensors by calling ProcessSound on each.
    /// Called by SoundEmitter.EmitSound; each sensor decides for itself whether it hears the sound.
    /// </summary>
    public static void Emit(SoundEvent soundEvent)
    {
        foreach (SoundSensor sensor in listeners)
            sensor.ProcessSound(soundEvent);
    }
}