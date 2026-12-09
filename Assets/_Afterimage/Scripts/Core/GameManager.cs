
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public enum GameState
{
    Playing,
    Paused,
    Cutscene,
    GameOver,
    Completed
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Configuration")]
    [SerializeField] private bool persistAcrossScenes = true;

    public GameState CurrentState { get; private set; }
        = GameState.Playing;

    public UnityEvent<GameState> OnGameStateChanged
        = new UnityEvent<GameState>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (persistAcrossScenes)
        {
            DontDestroyOnLoad(gameObject);
        }

        Time.timeScale = 1f;
    }

    public void SetGameState(GameState newState)
    {
        if (CurrentState == newState)
            return;

        CurrentState = newState;

        Time.timeScale =
            newState == GameState.Paused ? 0f : 1f;

        OnGameStateChanged.Invoke(newState);

        Debug.Log("Game State Changed: " + newState);
    }

    public void PauseGame()
    {
        SetGameState(GameState.Paused);
    }

    public void ResumeGame()
    {
        SetGameState(GameState.Playing);
    }

    public void StartCutscene()
    {
        SetGameState(GameState.Cutscene);
    }

    public void EndCutscene()
    {
        SetGameState(GameState.Playing);
    }

    public void LoadScene(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("Scene name cannot be empty.");
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void CompleteGame()
    {
        SetGameState(GameState.Completed);
    }

    public void GameOver()
    {
        SetGameState(GameState.GameOver);
    }
}
