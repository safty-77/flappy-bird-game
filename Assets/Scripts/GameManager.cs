using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game State")]
    private GameState currentState = GameState.Menu;
    private bool isPaused = false;

    [Header("References")]
    [SerializeField] private Bird bird;
    [SerializeField] private PipeGenerator pipeGenerator;
    [SerializeField] private UIManager uiManager;

    public enum GameState
    {
        Menu,
        Playing,
        Paused,
        GameOver
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (bird == null) bird = FindObjectOfType<Bird>();
        if (pipeGenerator == null) pipeGenerator = FindObjectOfType<PipeGenerator>();
        if (uiManager == null) uiManager = FindObjectOfType<UIManager>();

        SetGameState(GameState.Menu);
    }

    private void Update()
    {
        // Handle pause input
        if (Input.GetKeyDown(KeyCode.Escape) && currentState == GameState.Playing)
        {
            PauseGame();
        }

        // Handle restart input
        if (Input.GetKeyDown(KeyCode.R) && currentState == GameState.GameOver)
        {
            RestartGame();
        }

        // Start game from menu
        if (Input.GetKeyDown(KeyCode.Space) && currentState == GameState.Menu)
        {
            StartGame();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // This will be called through bird collision
        if (collision.CompareTag("Obstacle"))
        {
            EndGame();
        }
    }

    public void StartGame()
    {
        SetGameState(GameState.Playing);
        pipeGenerator.StartSpawning();
        uiManager.HideMenu();
        uiManager.ShowGameUI();
    }

    public void PauseGame()
    {
        if (currentState != GameState.Playing) return;

        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        SetGameState(isPaused ? GameState.Paused : GameState.Playing);
        uiManager.ShowPauseMenu(isPaused);
    }

    public void EndGame()
    {
        if (currentState == GameState.GameOver) return;

        SetGameState(GameState.GameOver);
        pipeGenerator.StopSpawning();
        bird.Die();
        ScoreManager.Instance.CheckAndSetHighScore();
        uiManager.ShowGameOver();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void SetGameState(GameState newState)
    {
        currentState = newState;
        Debug.Log($"Game State: {currentState}");
    }

    public GameState GetGameState()
    {
        return currentState;
    }

    public bool IsPaused()
    {
        return isPaused;
    }
}