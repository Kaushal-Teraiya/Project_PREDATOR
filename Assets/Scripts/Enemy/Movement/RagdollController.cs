using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

/// <summary>
/// Switches the enemy between animated and ragdoll. Caches the child Rigidbodies and Colliders
/// (excluding the root Rigidbody, the main CapsuleCollider and triggers) and toggles them together
/// with the Animator, NavMeshAgent and main capsule.
/// </summary>
public class RagdollController : MonoBehaviour
{
    private Rigidbody[] ragdollRigidbodies;
    private Collider[] ragdollColliders;

    private Rigidbody rootRigidbody;
    private CapsuleCollider mainCapsule;
    private Animator animator;
    private NavMeshAgent agent;
    public Rigidbody hips;

    public bool IsRagdollActive { get; private set; }

    void Awake()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        mainCapsule = GetComponentInChildren<CapsuleCollider>();
        rootRigidbody = GetComponent<Rigidbody>();

        CacheRagdollParts();
        DisableRagdoll();
    }

    void CacheRagdollParts()
    {
        List<Rigidbody> bodies = new List<Rigidbody>();
        List<Collider> colliders = new List<Collider>();

        foreach (var rb in GetComponentsInChildren<Rigidbody>())
        {
            if (rb == rootRigidbody)
                continue;

            bodies.Add(rb);
        }

        foreach (var col in GetComponentsInChildren<Collider>())
        {
            if (col == mainCapsule)
                continue;

            if (col.isTrigger)
                continue;

            colliders.Add(col);
        }

        ragdollRigidbodies = bodies.ToArray();
        ragdollColliders = colliders.ToArray();
    }

    /// <summary>
    /// Turns the ragdoll on: disables Animator, NavMeshAgent and the main capsule, makes ragdoll bodies
    /// non-kinematic with solid colliders, then applies an impulse to the hips Rigidbody. Does nothing if already active.
    /// </summary>
    public void EnableFullRagdoll(Vector3 forceDirection, float forceAmount)
    {
        if (IsRagdollActive)
            return;

        IsRagdollActive = true;
        agent.updatePosition = false;
        agent.updateRotation = false;
        animator.enabled = false;
        agent.enabled = false;
        mainCapsule.enabled = false;
        // rootRigidbody.isKinematic = true;
        foreach (var col in ragdollColliders)
        {
            if (col == null)
            { continue; }

            col.enabled = true;
            col.isTrigger = false;
        }

        foreach (var rb in ragdollRigidbodies)
            rb.isKinematic = false;

        Physics.SyncTransforms();

        ApplyForce(forceDirection, forceAmount);
    }

    /// <summary>
    /// Returns to animated mode: ragdoll bodies kinematic, their colliders as triggers, and Animator,
    /// NavMeshAgent and main capsule re-enabled. Also called from Awake.
    /// </summary>
    public void DisableRagdoll()
    {
        IsRagdollActive = false;

        foreach (var rb in ragdollRigidbodies)
            rb.isKinematic = true;

        foreach (var col in ragdollColliders)
        {
            col.enabled = true;
            col.isTrigger = true;
        }

        animator.enabled = true;
        agent.enabled = true;
        mainCapsule.enabled = true;
        //rootRigidbody.isKinematic = false;
    }

    void ApplyForce(Vector3 direction, float amount)
    {

        if (hips == null)
            return;

        hips.AddForce(direction * amount, ForceMode.Impulse);

    }
}