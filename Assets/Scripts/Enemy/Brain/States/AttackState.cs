using UnityEngine;
using UnityEngine.AI;

public class AttackState : IEnemyState
{
    private EnemyBrain brain;
    private AnimationClip currentAnimationClip;

    public AttackState(EnemyBrain brain)
    {
        this.brain = brain;
    }
    public void OnEnter()
    {
        // Debug.Log("ATTACK ENTER");
        var Enemy = brain.EnemyMovement;
        brain.SetAttackRegisterDistance(brain.CurrentAttackProfile);
        //brain.CurrentCombatStyle.Enter();


        if (!brain.IsInState(brain.AttackState))
        {
            return;
        }

        Enemy.Stop();
        Enemy.RotationIntent(EnemyMovement.RotationPriority.State, brain.player.transform.position);
        //Enemy.SetMovementMode(EnemyMovement.MovementMode.Idle);
        Enemy.DisableProximity();
        if (brain.CurrentAttackProfile == null)
        {
            // Debug.Log("[AttackState] CURRENT ATTACK PROFILE IS NULL");
        }

        SetupAnimation();
        // Surface attack
        if (!Enemy.IsCurrentMovementSurface(EnemyMovement.MovementSurface.Ground))
        {
            SurfaceLeapAttack();
        }
        else if (brain.CurrentAttackProfile.usesLeap)
        {
            GroundLeapAttack();
        }
        // brain.ApplyRootMotion(true);
        // Enemy.SyncHipsTracker();
        Enemy.Animator_SetBool("canExitAttack", false);
        Enemy.ResetAnimationIntent();

        Enemy.RequestAnimation(new AnimationIntent(AnimationType.Attack, 100));
        //Debug.Log("[Attack] In Attack..");
    }
    public void Tick()
    {
        var Enemy = brain.EnemyMovement;
        Enemy.RequestAnimation(new AnimationIntent(AnimationType.Attack, 100));

    }
    public void OnExit()
    {
        brain.EnemyMovement.SetRotationPermission(true);
        //brain.ApplyRootMotion(false);
        brain.EnemyMovement.EnableProximity();
        brain.EnemyMovement.Animator_ResetTrigger("Attack");
        brain.EnemyMovement.Animator_SetBool("canExitAttack", true);
    }

    public void HandleAttackHit()
    {
        if (TargetInRange(brain.player))
        {
            IDamageable damagable = brain.player.GetComponent<IDamageable>();
            if (damagable != null)
            {
                HitResult hitResult = new HitResult
                {
                    hitObject = brain.player,
                    hitDirection = brain.transform.forward,
                    hitForce = 0f,
                    hitNormal = Vector3.zero,
                    success = true

                };
                damagable.TakeDamage(hitResult, brain.AttackDamage);
            }
            //            Debug.Log("[Attack] Damage Applied.");
        }
    }

    public void HandleAttackEnd()
    {
        brain.NotifyAttackEnded();

        // BandPositionCoordinator.Instance.ReleaseBand(brain.GetCurrentCombatBand());
        // brain.SwitchState(brain.BufferState);
        //4TH AUGUST 2206 BACK AT IT , TRYNA REFACTOR ATTACK STATE INTO COMBAT STYLES LIKE "AttackReposition" , "berserkStyle" , "Hunter Style"
        brain.CurrentCombatStyle.HandleAttackEnd();

    }


    private void SetupAnimation()
    {
        // if (!brain.EnemyMovement.IsCurrentMovememntSurface(EnemyMovement.MovementSurface.Ground))
        // {
        //     var leapClip = brain.FarAttackAsset.attackAnimations;
        //     if (leapClip.Count == 0)
        //     {
        //         Debug.Log("[AttackState]NO CLIPS FOUND!");
        //     }
        //     currentAnimationClip = leapClip[Random.Range(0, leapClip.Count)];
        //     brain.OverrideAttackAnimation(currentAnimationClip);
        //     return;
        // }
        var clips = brain.CurrentAttackProfile.attackAnimations;
        if (clips.Count == 0)
        {
            // Debug.Log("[AttackState]NO CLIPS FOUND!");
        }
        currentAnimationClip = clips[Random.Range(0, clips.Count)];
        brain.OverrideAttackAnimation(currentAnimationClip);


        //  Debug.Log("current Animation clip name :" + currentAnimationClip.name);
        // Debug.Log("current attack profile :" + brain.CurrentAttackProfile.name);
    }

    private bool TargetInRange(GameObject target)
    {
        var distance = Vector3.Distance(brain.transform.position, target.transform.position);
        return distance <= brain.AttackRegisterDistance;
    }

    private void GroundLeapAttack()
    {
        var predictionTime = brain.CurrentAttackProfile.leapDelay + brain.CurrentAttackProfile.leapDuration;
        var predictionDistance = brain.GetPredictionDistance();
        var predictedPosition = brain.PredictPlayerPosition(predictionTime, predictionDistance);
        var direction = (predictedPosition - brain.transform.position).normalized;
        //Later use 50% chances of acting dumb by changing predicted position to simple player.transform.position
        var targetPosition = predictedPosition - direction * (brain.CloseAttackAsset.minRange - 1.2f);
        NavMeshHit navHit;

        if (NavMesh.SamplePosition(targetPosition, out navHit, 20f, NavMesh.AllAreas))
        {
            targetPosition = navHit.position;
        }
        brain.EnemyMovement.StartLeap(targetPosition, brain.CurrentAttackProfile.leapDelay, brain.CurrentAttackProfile.leapDuration, brain.CurrentAttackProfile.leapArcHeight);
    }

    private void SurfaceLeapAttack()
    {
        Vector3 direction = (brain.player.transform.position - brain.transform.position).normalized;
        direction.y = 0;
        Vector3 targetPosition = brain.player.transform.position - direction * 3f;
        NavMeshHit navHit;
        if (NavMesh.SamplePosition(targetPosition, out navHit, 2f, NavMesh.AllAreas))
        {
            targetPosition = navHit.position;
        }

        Quaternion targetRotation = Quaternion.LookRotation(brain.transform.forward, Vector3.up);

        brain.EnemyMovement.StartLeap(
            targetPosition,
            0f, // or brain.CurrentAttackProfile.leapDelay
            1f, // or brain.CurrentAttackProfile.leapDuration
            3f, targetRotation);

        //brain.EnemyMovement.SetCurrentMovementSurface(EnemyMovement.MovementSurface.Ground);
    }
}
