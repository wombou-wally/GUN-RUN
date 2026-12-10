using UnityEngine;
using UnityEngine.SceneManagement;

// Lives on the FailCanvas prefab. Shows the fail panel when the state becomes Failed.
public class FailMenu : MonoBehaviour
{
    [SerializeField] private GameObject failPanel;
    [SerializeField] private int mainMenuSceneIndex = 0;

    private void Start()
    {
        failPanel.SetActive(false);
        GameStateManager.Instance.OnStateChanged += HandleStateChanged;
    }

    private void OnDestroy()
    {
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.OnStateChanged -= HandleStateChanged;
        }
    }

    private void HandleStateChanged(GameState state)
    {
        failPanel.SetActive(state == GameState.Failed);
    }

    // Restart button: reloads the current scene.
    public void Retry()
    {
        GameStateManager.Instance.Restart();
    }

    // Exit button: back to the main menu.
    public void ExitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneIndex);
    }
}
