using UnityEngine;

/// <summary>
/// Plain C# class owned by EnemyBrain that wraps the SoundSensor and VisionSensor.
/// Tracks the last stimulus (sound or peripheral glimpse), the last confirmed sighting, the vision result and a snapshot position for investigation. The brain reads these each frame.
/// </summary>
public class PerceptionController
{
    private readonly EnemyBrain brain;
    private readonly SoundSensor soundSensor;
    private readonly VisionSensor visionSensor;

    public Vector3 LastStimulusPosition { get; private set; }
    public float LastStimulusTime { get; private set; }
    public Vector3 LastConfirmedPosition { get; private set; }
    public float LastConfirmedSeenTime { get; private set; }
    public VisionSensor.visibilityResult PreviousResult { get; private set; }
    public VisionSensor.visibilityResult CurrentResult { get; private set; }
    public Vector3 SnapshotPosition { get; private set; }

    public PerceptionController(EnemyBrain brain, SoundSensor soundSensor, VisionSensor visionSensor)
    {
        this.brain = brain;
        this.soundSensor = soundSensor;
        this.visionSensor = visionSensor;
    }

    /// <summary>
    /// Subscribes to SoundSensor.OnSoundHeard and VisionSensor.OnPeripheralGlimpse so stimuli are recorded.
    /// </summary>
    public void Initialize()
    {
        soundSensor.OnSoundHeard += HandleSoundStimulus;
        visionSensor.OnPeripheralGlimpse += HandlePeripheralStimulus;
    }

    /// <summary>
    /// Called by EnemyBrain each frame. Reads the VisionSensor result, stores the last confirmed position/time when the player is seen in the centre of vision,
    /// and takes one SnapshotPosition when visibility goes from None to Investigate.
    /// Also adds a Proximity rotation intent toward the player when the player is within ProximityRadius, not visible, not blocked, and the enemy is not in AttackState.
    /// </summary>
    public void Tick()
    {
        if (visionSensor != null)
        {
            CurrentResult = visionSensor.VisibilityResult;

            if (HasVision() && IsCenterVision())
            {
                LastConfirmedPosition = visionSensor.LastSeenPosition;
                LastConfirmedSeenTime = visionSensor.LastSeenTime;
            }

            //Only take 1 snapshot of playerposition for investigation on transition from none type of visibility into investigate  visibility
            if (CurrentResult == VisionSensor.visibilityResult.Investigate && PreviousResult == VisionSensor.visibilityResult.None)
            {
                SnapshotPosition = visionSensor.LastSeenPosition;
            }

            PreviousResult = CurrentResult;
        }

        Vector3 origin = visionSensor.transform.position;
        Vector3 direction = brain.player.transform.position - visionSensor.transform.position;
        float distance = direction.magnitude;
        //  bool recentlyChasing = currentlyChasing || Time.time - lastChaseTime <= visionGraceDuration;
        RaycastHit hit;

        if (distance < brain.ProximityRadius && !HasVision() && !brain.IsInState(brain.AttackState)) //this means even if we are not in enemy's vision it can still sense us if we are near them
        {
            if (!Physics.Raycast(origin, direction.normalized, out hit, distance, brain.ProximityObstacleMask))
            {
                brain.EnemyMovement.RotationIntent(EnemyMovement.RotationPriority.Proximity, origin + direction.normalized);
            }
            //later we can add closest player for multiplayer here
            // Debug.Log(hit.collider.gameObject.layer);
        }
    }

    public bool HasVision()
    {
        return visionSensor.HasLineOfSight;
    }

    /// <summary>
    /// True when the vision sensor's AngleFactor is above 0.5, meaning the player is near the centre of the view cone.
    /// </summary>
    public bool IsCenterVision()
    {
        return visionSensor.AngleFactor > 0.5f;
    }

    public bool CheckVisibilityResult(VisionSensor.visibilityResult expectedResult)
    {
        return visionSensor != null && visionSensor.VisibilityResult == expectedResult;
    }

    /// <summary>
    /// True if the player was last confirmed seen within the brain's VisionGraceDuration.
    /// </summary>
    public bool WasRecentlyChasing()
    {
        return Time.time - LastConfirmedSeenTime <= brain.VisionGraceDuration;
    }

    /// <summary>
    /// Resets LastStimulusPosition and clears the sound sensor's remembered sound.
    /// </summary>
    public void ClearStimulus()
    {
        LastStimulusPosition = Vector3.zero;
        soundSensor.ClearSound();
    }

    /// <summary>
    /// Disables both the vision and sound sensor components.
    /// </summary>
    public void DisablePerception()
    {
        visionSensor.enabled = false;
        soundSensor.enabled = false;
    }

    private void HandleSoundStimulus(Vector3 position)
    {
        LastStimulusPosition = position;
        LastStimulusTime = Time.time;
    }

    /// <summary>
    /// Records the glimpse as the last stimulus and asks EnemyMovement to turn toward it (RotationPriority.State).
    /// </summary>
    private void HandlePeripheralStimulus(Vector3 position)
    {
        LastStimulusPosition = position;
        LastStimulusTime = Time.time;
        brain.EnemyMovement.RotationIntent(EnemyMovement.RotationPriority.State, position);
    }
}
