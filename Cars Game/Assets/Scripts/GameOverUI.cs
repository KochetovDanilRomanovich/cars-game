using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [Header("Панель")]
    [SerializeField] private GameObject gameOverPanel;

    [Header("Тексты")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI coinsText;
    [SerializeField] private TextMeshProUGUI timeText;

    [Header("Кнопки")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;

    [Header("Ссылки")]
    [SerializeField] private GameManager gameManager;

    private void Start()
    {
        gameOverPanel.SetActive(false);
        gameManager.OnGameOver += ShowResults;

        restartButton.onClick.AddListener(OnRestart);
        menuButton.onClick.AddListener(OnMenu);
    }

    private void OnDestroy()
    {
        if (gameManager != null)
            gameManager.OnGameOver -= ShowResults;
    }

    private void ShowResults(GameResult result)
    {
        gameOverPanel.SetActive(true);
        scoreText.text = $"Очки: {result.Score}";
        coinsText.text = $"Монеты: +{result.Coins}";
        timeText.text = $"Время: {result.Time:F1}с";
    }

    private void OnRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnMenu()
    {
    #if UNITY_EDITOR
        UnityEditor.Selection.activeObject = null;
    #endif
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}