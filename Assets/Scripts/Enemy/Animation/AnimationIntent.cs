/// <summary>
/// Kinds of animation an enemy can request through an AnimationIntent.
/// </summary>
public enum AnimationType
{
    None,
    Idle,
    Walk,
    Run,
    SurfaceCrawl,
    CrawlJump,
    Reposition,
    Attack,
    Death,
    HitReaction
}

/// <summary>
/// A request to play an AnimationType with a priority. Passed to EnemyMovement.RequestAnimation, which resolves requests in ApplyAnimationIntent.
/// </summary>
[System.Serializable]
public struct AnimationIntent
{
    public AnimationType animationType;
    public int priority;

    public AnimationIntent(AnimationType type, int priority)
    {
        animationType = type;
        this.priority = priority;
    }

}

