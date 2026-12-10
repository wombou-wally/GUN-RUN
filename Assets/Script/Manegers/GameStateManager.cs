using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Menu,
    Playing,
    Paused,
    Won,
    Failed,
}

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    [Tooltip("State the game starts in. Use Playing to test a level without going through the menu.")]
    [SerializeField] private GameState startState = GameState.Playing;

    public GameState CurrentState { get; private set; }
    public bool IsPlaying => CurrentState == GameState.Playing;

    // Everything that cares about the state (UI, sound, gun) subscribes to this.
    public event Action<GameState> OnStateChanged;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // Initial state skips the transition rules on purpose.
        ApplyState(startState);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;

        if (Instance == this)
        {
            Instance = null;
        }
    }

    // Named methods so UI buttons and other scripts can call them directly.
    public void StartGame() => SetState(GameState.Playing);
    public void Pause() => SetState(GameState.Paused);
    public void Resume() => SetState(GameState.Playing);
    public void Win() => SetState(GameState.Won);
    public void Fail() => SetState(GameState.Failed);

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void SetState(GameState newState)
    {
        if (!IsValidTransition(CurrentState, newState)) return;

        ApplyState(newState);
    }

    private bool IsValidTransition(GameState from, GameState to)
    {
        switch (from)
        {
            case GameState.Menu:
                return to == GameState.Playing;
            case GameState.Playing:
                return to == GameState.Paused || to == GameState.Won || to == GameState.Failed;
            case GameState.Paused:
                return to == GameState.Playing;
            default:
                // Won and Failed are final until the scene restarts.
                return false;
        }
    }

    private void ApplyState(GameState newState)
    {
        CurrentState = newState;
        Time.timeScale = newState == GameState.Paused ? 0f : 1f;

        Debug.Log($"Game state: {newState}");
        OnStateChanged?.Invoke(newState);
    }

    // Right-click the component header in Play mode to test without a goal or UI.
    [ContextMenu("Test Win")] private void TestWin() => Win();
    [ContextMenu("Test Fail")] private void TestFail() => Fail();
}