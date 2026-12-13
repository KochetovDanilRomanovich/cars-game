using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using VContainer;
using DG.Tweening;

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

    private GameManager _gameManager;

    [Inject]
    public void Construct(GameManager gameManager)
    {
        _gameManager = gameManager;
        _gameManager.OnGameOver += ShowResults;
    }

    private void Start()
    {
        gameOverPanel.SetActive(false);
        restartButton.onClick.AddListener(OnRestart);
        menuButton.onClick.AddListener(OnMenu);
    }

    private void OnDestroy()
    {
        if (_gameManager != null)
            _gameManager.OnGameOver -= ShowResults;
    }

    private void ShowResults(GameResult result)
    {
        gameOverPanel.SetActive(true);
    
        gameOverPanel.transform.localScale = Vector3.zero;

        gameOverPanel.transform.DOScale(Vector3.one, 0.5f)
            .SetEase(Ease.OutBack)
            .SetUpdate(true); 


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