using UnityEngine;
using UnityEngine.Events;

public class FinishLine : MonoBehaviour
{
    [Tooltip("Tells us how many enemies are still alive")][SerializeField] private EnemySpawner enemySpawner;

    [Tooltip("Called when the gun reaches the line but enemies are still alive. Hook your UI message here.")]
    public UnityEvent onBlocked;

    private void OnTriggerEnter(Collider other)
    {
        // Only the gun can finish the level.
        if (other.GetComponentInParent<Gun>() == null) return;

        if (GameStateManager.Instance == null || !GameStateManager.Instance.IsPlaying) return;

        if (enemySpawner.AliveCount > 0)
        {
            onBlocked.Invoke();
            return;
        }

        GameStateManager.Instance.Win();
    }
}
