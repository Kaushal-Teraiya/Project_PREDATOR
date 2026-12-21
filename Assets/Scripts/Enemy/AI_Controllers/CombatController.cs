using UnityEngine;

/// <summary>
/// Plain C# helper owned by EnemyBrain (created with the brain and PlayerMovement) that holds combat-band logic.
/// Picks Close/Mid/Far bands, computes band ranges, predicts the player position, picks an attack angle slice and tracks attack cooldown.
/// </summary>
public class CombatController
{
    private readonly EnemyBrain brain;
    private readonly PlayerMovement playerMovement;

    public CombatController(EnemyBrain brain, PlayerMovement playerMovement)
    {
        this.brain = brain;
        this.playerMovement = playerMovement;
    }

    /// <summary>
    /// Randomly picks Close, Mid or Far (roughly one third each) and tells the brain via SetCombatBand with the matching attack asset.
    /// </summary>
    public void SelectNextBand()
    {
        var value = UnityEngine.Random.value;

        if (value < 0.33f)
        {
            brain.SetCombatBand(EnemyBrain.CombatBand.Close, brain.CloseAttackAsset);
        }
        else if (value < 0.66f)
        {
            brain.SetCombatBand(EnemyBrain.CombatBand.Mid, brain.MidAttackAsset);
        }
        else
        {
            brain.SetCombatBand(EnemyBrain.CombatBand.Far, brain.FarAttackAsset);
        }
    }

    /// <summary>
    /// Same as SelectNextBand but only chooses between Close and Mid (50/50).
    /// </summary>
    public void SelectCloseOrMidBand()
    {
        if (UnityEngine.Random.value < 0.5f)
            brain.SetCombatBand(EnemyBrain.CombatBand.Close, brain.CloseAttackAsset);
        else
            brain.SetCombatBand(EnemyBrain.CombatBand.Mid, brain.MidAttackAsset);
    }

    /// <summary>
    /// Returns (min, max) range for an attack profile. While the player isPerformingAction, Mid and Far ranges are scaled by the brain's MidBandCompression / FarBandCompression.
    /// Guarantees max is at least min plus a 0.4 safety margin.
    /// </summary>
    public Vector2 GetEffectiveBandRange(AttackTypes attackProfile)
    {
        var effectiveMinRange = attackProfile.minRange;
        var effectiveMaxRange = attackProfile.maxRange;

        if (playerMovement.isPerformingAction)
        {
            if (attackProfile == brain.MidAttackAsset)
            {
                effectiveMaxRange *= brain.MidBandCompression;
                effectiveMinRange *= brain.MidBandCompression;
            }
            else if (attackProfile == brain.FarAttackAsset)
            {
                effectiveMaxRange *= brain.FarBandCompression;
                effectiveMinRange *= brain.FarBandCompression;
            }
        }

        float safetyMargin = 0.4f;

        if (effectiveMaxRange < effectiveMinRange + safetyMargin)
            effectiveMaxRange = effectiveMinRange + safetyMargin;

        return new Vector2(effectiveMinRange, effectiveMaxRange);
    }

    /// <summary>
    /// Checks whether the enemy's distance to the player fits the current combat band, using the CurrentAttackProfile's attackRange and the brain's BandDistanceTolerance.
    /// Used by EnemyBrain to decide when the chase state may switch to attack.
    /// </summary>
    public bool IsInCombatBand()
    {
        // if (brain.CurrentAttackProfile == null)
        //     return false;

        float distanceToPlayer = Vector3.Distance(brain.transform.position, brain.player.transform.position);
        float desiredBandDistance = GetDesiredBandDistance(brain.GetCurrentCombatBand(), brain.CurrentAttackProfile) / 2f;
        float positioning = Mathf.Abs(distanceToPlayer - desiredBandDistance);

        return positioning <= desiredBandDistance + brain.BandDistanceTolerance;
    }

    // NOTE: every branch returns currentProfile.attackRange, so the band checks do not change the result.
    private float GetDesiredBandDistance(EnemyBrain.CombatBand combatBand, AttackTypes currentProfile)
    {
        if (combatBand == EnemyBrain.CombatBand.Far && currentProfile == brain.FarAttackAsset)
            return currentProfile.attackRange;
        else if (combatBand == EnemyBrain.CombatBand.Mid && currentProfile == brain.MidAttackAsset)
            return currentProfile.attackRange;
        else
            return currentProfile.attackRange;
    }

    /// <summary>
    /// Estimates where the player will be: current position plus horizontal velocity times predictionTime, with the offset clamped to maxPredictionDistance.
    /// Returns the current position if the player is nearly stationary.
    /// </summary>
    public Vector3 PredictPlayerPosition(float predictionTime, float maxPredictionDistance)
    {
        var playerVelocity = playerMovement.GetPlayerVelocity();
        playerVelocity.y = 0f;

        if (playerVelocity.sqrMagnitude < 0.01f)
            return brain.player.transform.position;

        Vector3 predictedOffset = playerVelocity * predictionTime;

        if (predictedOffset.magnitude > maxPredictionDistance)
            predictedOffset = predictedOffset.normalized * maxPredictionDistance;

        return brain.player.transform.position + predictedOffset;
    }

    /// <summary>
    /// Returns an angle (degrees) around the player for the enemy to position at.
    /// Far attacks or a stationary player give a fully random angle; otherwise it picks within SliceHalfAngle of the player's facing (if moving forward) or the opposite side (if moving backward). Also sets the brain's Debug_ fields.
    /// </summary>
    public float ChooseBandSlice()
    {
        if (brain.CurrentAttackProfile == brain.FarAttackAsset)
            return UnityEngine.Random.Range(0f, 360f);

        var velocity = playerMovement.GetPlayerVelocity();
        velocity.y = 0f;

        if (velocity.sqrMagnitude < 0.01f)
            return UnityEngine.Random.Range(0f, 360f);

        var movementDirection = velocity.normalized;
        var movementIntent = Vector3.Dot(brain.player.transform.forward, movementDirection);
        Vector3 facing = brain.player.transform.forward;

        float movementAngle = Mathf.Atan2(facing.z, facing.x) * Mathf.Rad2Deg;

        brain.Debug_movementAngle = movementAngle;
        brain.Debug_FrontSemiCircle = brain.Debug_BackSemiCircle = false;

        if (movementIntent > 0.3f)
        {
            brain.Debug_FrontSemiCircle = true;
            return UnityEngine.Random.Range(movementAngle - brain.SliceHalfAngle, movementAngle + brain.SliceHalfAngle);
        }
        else if (movementIntent < -0.3f)
        {
            brain.Debug_BackSemiCircle = true;
            float oppositeAngle = movementAngle + 180f;
            return UnityEngine.Random.Range(oppositeAngle - brain.SliceHalfAngle, oppositeAngle + brain.SliceHalfAngle);
        }
        else
        {
            return UnityEngine.Random.Range(0f, 360f);
        }
    }

    /// <summary>
    /// True while less than the brain's AttackCooldown has passed since the last attack ended (GetLastAttackEndTime).
    /// </summary>
    public bool IsInCooldown()
    {
        return Time.time - brain.GetLastAttackEndTime() < brain.AttackCooldown;
    }

    /// <summary>
    /// Records the current time as the last attack end time on the brain, which starts the cooldown checked by IsInCooldown.
    /// </summary>
    public void NotifyAttackEnded()
    {
        brain.SetLastAttackEndTime(Time.time);
    }

    /// <summary>
    /// Passes the profile's attackRegisterDistance to the brain through SetAttackRegisterDistanceInternal.
    /// </summary>
    public void SetAttackRegisterDistance(AttackTypes currentProfile)
    {
        brain.SetAttackRegisterDistanceInternal(currentProfile.attackRegisterDistance);
    }
}