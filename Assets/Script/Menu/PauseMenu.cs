using UnityEngine;
using UnityEngine.SceneManagement;

// Lives on the PauseMenu object in the game scene. Escape pauses and resumes.
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private OptionsMenu optionsMenu;
    [SerializeField] private int mainMenuSceneIndex = 0;

    private void Start()
    {
        pausePanel.SetActive(false);
        GameStateManager.Instance.OnStateChanged += HandleStateChanged;
    }

    private void OnDestroy()
    {
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.OnStateChanged -= HandleStateChanged;
        }
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        if (GameStateManager.Instance.IsPlaying)
        {
            GameStateManager.Instance.Pause();
        }
        else if (GameStateManager.Instance.CurrentState == GameState.Paused)
        {
            Resume();
        }
    }

    // Shows the pause panel only while the state is Paused.
    private void HandleStateChanged(GameState state)
    {
        pausePanel.SetActive(state == GameState.Paused);
    }

    // Resume button.
    public void Resume()
    {
        optionsMenu.gameObject.SetActive(false);
        GameStateManager.Instance.Resume();
    }

    // Options button.
    public void OpenOptions()
    {
        optionsMenu.Open();
    }

    // Exit button: back to the main menu, not out of the game.
    public void ExitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneIndex);
    }
}
