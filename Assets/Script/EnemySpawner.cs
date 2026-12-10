using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Rail")]
    [Tooltip("Where enemies start appearing")][SerializeField] private Transform railStart;
    [Tooltip("Where enemies stop appearing")][SerializeField] private Transform railEnd;

    [Header("Enemies")]
    [Tooltip("Enemy prefab (needs the Enemy script and a collider)")][SerializeField] private GameObject enemyPrefab;
    [Tooltip("How many enemies to spawn")][SerializeField] private int enemyCount = 5;

    // How many enemies are still alive. The finish line reads this.
    public int AliveCount { get; private set; }

    private void OnEnable()
    {
        Enemy.OnEnemyDied += EnemyDied;
    }

    private void OnDisable()
    {
        Enemy.OnEnemyDied -= EnemyDied;
    }

    private void Start()
    {
        if (enemyPrefab == null || railStart == null || railEnd == null)
        {
            Debug.LogError("EnemySpawner: assign the prefab, rail start and rail end.");
            return;
        }

        for (int i = 0; i < enemyCount; i++)
        {
            // Cut the rail into enemyCount sections and pick a random spot inside each one.
            float t = (i + Random.value) / enemyCount;
            Vector3 position = Vector3.Lerp(railStart.position, railEnd.position, t);

            Instantiate(enemyPrefab, position, Quaternion.identity, transform);
            AliveCount++;
        }
    }

    private void EnemyDied(Enemy enemy)
    {
        AliveCount--;
    }
}
