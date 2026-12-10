using UnityEngine;
using UnityEngine.SceneManagement;

// Lives on the WinMenu object in the game scene. Shows the win panel when the state becomes Won.
public class WinMenu : MonoBehaviour
{
    [SerializeField] private GameObject winPanel;
    [SerializeField] private int mainMenuSceneIndex = 0;

    private void Start()
    {
        winPanel.SetActive(false);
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
        winPanel.SetActive(state == GameState.Won);
    }

    // Retry button: reloads the current scene.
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
