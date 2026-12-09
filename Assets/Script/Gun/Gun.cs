using UnityEngine;

public class Gun : MonoBehaviour
{
    [Header("Shooting")]
    [Tooltip("Ray origin. Its right axis points down the barrel.")][SerializeField] private Transform muzzle;
    [Tooltip("Gun Range")][SerializeField] private float gunRange = 20f;
    [Tooltip("Gun Damage")][SerializeField] private float damage = 20f;

    [Header("Timing")]
    [Tooltip("Shoot cool down in seconds")][SerializeField] private float fireRate = 0.5f;

    [Header("Recoil")]
    [Tooltip("Speed the gun is thrown back at, opposite to the barrel (units per second)")][SerializeField] private float kickSpeed = 7f;
    [Tooltip("Spin given on each shot (radians per second). About 6.3 is one turn per second.")][SerializeField] private float spinSpeed = 4.5f;
    [Tooltip("World axis across the rail that the gun spins around. Flip the sign to flip the direction.")][SerializeField] private Vector3 spinAxis = Vector3.forward;

    [Header("Flight Feel")]
    [Tooltip("Multiplies Physics gravity for the gun only. Lower is floatier.")][SerializeField] private float gravityScale = 1f;
    [Tooltip("How quickly the spin fades in flight")][SerializeField] private float spinDamping = 0.5f;

    [Header("Bullet")]
    [Tooltip("Visual bullet prefab")][SerializeField] private Bullet bulletPrefab;
    [Tooltip("Visual bullet speed")][SerializeField] private float bulletSpeed = 50f;

    private Rigidbody rb;
    private float nextFireTime;

    // Single source of truth for where the barrel points.
    private Vector3 BarrelDirection => muzzle.right;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false; // gravity is applied manually in FixedUpdate
        rb.linearDamping = 0f;
        rb.angularDamping = spinDamping;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.maxAngularVelocity = Mathf.Max(rb.maxAngularVelocity, spinSpeed);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    private void FixedUpdate()
    {
        rb.AddForce(Physics.gravity * gravityScale, ForceMode.Acceleration);
    }

    public void Shoot()
    {
        Vector3 endPoint = muzzle.position + BarrelDirection * gunRange;
        Debug.DrawRay(muzzle.position, BarrelDirection * gunRange, Color.green, 10f);

        if (Physics.Raycast(muzzle.position, BarrelDirection, out RaycastHit hit, gunRange))
        {
            endPoint = hit.point;

            if (hit.collider.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.TakeDamage(damage);
            }

            Debug.Log(hit.collider.gameObject);
        }

        Bullet newBullet = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
        newBullet.Launch(endPoint, bulletSpeed);

        Recoil();
    }

    public void Recoil()
    {
        // Same throw and same spin every shot, whatever the gun was doing before.
        rb.linearVelocity = -BarrelDirection * kickSpeed;
        rb.angularVelocity = spinAxis.normalized * spinSpeed;
    }
}