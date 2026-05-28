using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject gameUIPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI gameOverHighScoreText;

    private void Start()
    {
        // Initial setup
        if (menuPanel) menuPanel.SetActive(true);
        if (gameUIPanel) gameUIPanel.SetActive(false);
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (pausePanel) pausePanel.SetActive(false);

        UpdateScoreDisplay();
    }

    private void Update()
    {
        if (GameManager.Instance.GetGameState() == GameManager.GameState.Playing)
        {
            UpdateScoreDisplay();
        }
    }

    private void UpdateScoreDisplay()
    {
        int currentScore = ScoreManager.Instance.GetCurrentScore();
        int highScore = ScoreManager.Instance.GetHighScore();

        if (scoreText != null)
            scoreText.text = $"Score: {currentScore}";

        if (highScoreText != null)
            highScoreText.text = $"High Score: {highScore}";
    }

    public void ShowGameUI()
    {
        if (gameUIPanel) gameUIPanel.SetActive(true);
    }

    public void HideMenu()
    {
        if (menuPanel) menuPanel.SetActive(false);
    }

    public void ShowGameOver()
    {
        if (gameOverPanel) gameOverPanel.SetActive(true);

        // Display final scores
        int currentScore = ScoreManager.Instance.GetCurrentScore();
        int highScore = ScoreManager.Instance.GetHighScore();

        if (finalScoreText != null)
            finalScoreText.text = $"Score: {currentScore}";

        if (gameOverHighScoreText != null)
            gameOverHighScoreText.text = $"High Score: {highScore}";
    }

    public void ShowPauseMenu(bool show)
    {
        if (pausePanel) pausePanel.SetActive(show);
    }

    public void OnPlayButtonClicked()
    {
        GameManager.Instance.StartGame();
    }

    public void OnRestartButtonClicked()
    {
        GameManager.Instance.RestartGame();
    }

    public void OnPauseButtonClicked()
    {
        GameManager.Instance.PauseGame();
    }

    public void OnResumeButtonClicked()
    {
        GameManager.Instance.PauseGame();
    }

    public void OnQuitButtonClicked()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}