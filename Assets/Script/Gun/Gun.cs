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

    [Header("Ground")]
    [Tooltip("Extra upward speed added to the kick when shooting while touching the ground")][SerializeField] private float groundAssistSpeed = 6f;

    [Header("Flight Feel")]
    [Tooltip("Multiplies Physics gravity for the gun only. Lower is floatier.")][SerializeField] private float gravityScale = 1f;
    [Tooltip("How quickly the spin fades in flight")][SerializeField] private float spinDamping = 0.5f;

    [Header("Bullet")]
    [Tooltip("Visual bullet prefab")][SerializeField] private Bullet bulletPrefab;
    [Tooltip("Visual bullet speed")][SerializeField] private float bulletSpeed = 50f;

    private Rigidbody rb;
    private float nextFireTime;
    private int groundContacts; // how many ground pieces we touch right now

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
        // No shooting while paused, won or failed.
        if (GameStateManager.Instance != null && !GameStateManager.Instance.IsPlaying) return;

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

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            groundContacts++;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            groundContacts--;
        }
    }

    public void Shoot()
    {
        Vector3 endPoint = muzzle.position + BarrelDirection * gunRange;
        Debug.DrawRay(muzzle.position, BarrelDirection * gunRange, Color.green, 10f);

        IDamageable target = null; // stays empty if the ray hits nothing damageable

        if (Physics.Raycast(muzzle.position, BarrelDirection, out RaycastHit hit, gunRange))
        {
            endPoint = hit.point;

            hit.collider.TryGetComponent<IDamageable>(out target);

            Debug.Log(hit.collider.gameObject);
        }

        Bullet newBullet = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayGunshot();
        newBullet.Launch(endPoint, bulletSpeed, target, damage);

        Recoil();
    }

    public void Recoil()
    {
        // Same throw and same spin every shot, whatever the gun was doing before.
        Vector3 kick = -BarrelDirection * kickSpeed;

        Debug.Log($"Shot. Ground contacts: {groundContacts}");

        // Lying on the ground, the recoil alone can push the gun into the floor.
        // Guarantee at least groundAssistSpeed upward, whatever the kick says.
        if (groundContacts > 0)
        {
            kick.y = Mathf.Max(kick.y, groundAssistSpeed);
        }

        rb.linearVelocity = kick;
        rb.angularVelocity = spinAxis.normalized * spinSpeed;
    }
}