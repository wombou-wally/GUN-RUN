using System;
using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    // Raised once per enemy, at the moment it dies.
    public static event Action<Enemy> OnEnemyDied;

    [Tooltip("Health")][SerializeField] private float health = 100f;
    [Tooltip("Seconds before the dead enemy is removed (room for a death animation)")][SerializeField] private float destroyDelay = 0f;

    private bool isDead;

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        health -= damage;
        Debug.Log($"Health:{health}");

        if (health <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        OnEnemyDied?.Invoke(this);
        Destroy(gameObject, destroyDelay);
    }
}