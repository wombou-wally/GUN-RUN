using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Tooltip("Build index of the game scene (File > Build Profiles > Scene List)")][SerializeField] private int gameSceneIndex = 1;
    [Tooltip("The OptionsCanvas prefab instance in this scene")][SerializeField] private OptionsMenu optionsMenu;

    public void StartGame()
    {
        Time.timeScale = 1f; // in case we come back from a paused game
        SceneManager.LoadScene(gameSceneIndex);
    }

    public void OpenOptions()
    {
        optionsMenu.Open();
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
