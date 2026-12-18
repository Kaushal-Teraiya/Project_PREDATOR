using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Trigger-collider sensor that tracks nearby EnemyMovement and PlayerMovement objects.
/// Used to detect close neighbours and compute a separation direction away from other enemies.
/// </summary>
public class ProximitySensor : MonoBehaviour
{
    private HashSet<EnemyMovement> otherZombies = new HashSet<EnemyMovement>();
    private HashSet<PlayerMovement> players = new HashSet<PlayerMovement>();
    private EnemyMovement myself;
    private bool isPlayer;

    //private Transform myself;
    void Awake()
    {
        myself = GetComponentInParent<EnemyMovement>();
    }
    /// <summary>
    /// Adds other enemies (not this enemy itself) to otherZombies and a PlayerMovement to players when they enter the trigger.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        var fella = other.gameObject.GetComponentInParent<EnemyMovement>();
        var _player = other.gameObject.GetComponent<PlayerMovement>();

        if (fella != null && fella != myself)
        {
            otherZombies.Add(fella);
        }

        if (_player != null)
        {
            players.Add(_player);
        }

    }

    public IEnumerable<EnemyMovement> NearbyZombies()
    {
        foreach (var zombie in otherZombies)
        {
            yield return zombie;
        }
    }

    public IEnumerable<PlayerMovement> NearbyPlayer()
    {
        foreach (var player in players)
        {
            yield return player;
        }
    }

    /// <summary>
    /// Removes an enemy from otherZombies when it leaves the trigger.
    /// </summary>
    void OnTriggerExit(Collider other)
    {
        var fella = other.gameObject.GetComponentInParent<EnemyMovement>();

        if (fella != null && fella != myself)
        {
            otherZombies.Remove(fella);
        }

    }
    public bool HasNearbyPlayer()
    {
        return players.Count > 0;
    }
    public bool HasNearbyEnemy()
    {
        return otherZombies.Count > 0;
    }

    /// <summary>
    /// Returns a normalized flat (y = 0) direction pointing away from the nearby enemies, built by summing the unit directions from each one to this enemy.
    /// Returns Vector3.zero if there are none.
    /// </summary>
    public Vector3 GetSeparationDirection()
    {
        if (otherZombies.Count == 0)
        {
            return Vector3.zero;
        }

        Vector3 separation = Vector3.zero;

        foreach (var zombie in otherZombies)
        {
            Vector3 direction = myself.transform.position - zombie.transform.position;
            direction.y = 0f;
            direction.Normalize();
            separation += direction;
        }

        if (separation == Vector3.zero)
        {
            return Vector3.zero;
        }
        else
        {
            return separation.normalized;
        }
    }
}
