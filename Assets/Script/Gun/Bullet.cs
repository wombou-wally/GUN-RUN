using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Vector3 target;
    private float speed;
    private bool launched;
    private IDamageable damageable;
    private float damage;

    public void Launch(Vector3 targetPoint, float bulletSpeed, IDamageable damageTarget, float damageAmount)
    {
        target = targetPoint;
        speed = bulletSpeed;
        damageable = damageTarget;
        damage = damageAmount;
        launched = true;
    }

    private void Update()
    {
        if (!launched) return;

        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (transform.position == target)
        {
            // Damage lands when the bullet arrives, only if the target still exists.
            if (damageable != null && (damageable as Object) != null)
            {
                damageable.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }
}