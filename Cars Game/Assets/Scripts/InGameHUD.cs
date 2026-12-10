using UnityEngine;
using TMPro;

public class InGameHUD : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private GameManager gameManager;
    
    [Header("UI Элементы")]
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI speedText;
    
    [Header("Настройки скорости")]
    [Tooltip("Множитель для перевода юнитов Unity в км/ч (обычно 3.6)")]
    [SerializeField] private float speedToKmhMultiplier = 3.6f;


    private void Start()
    {
        gameManager.OnScoreChanged += UpdateScore;
        gameManager.OnGameOver += HandleGameOver;
        
        UpdateScore(gameManager.CurrentScore);
        if (hudPanel != null) hudPanel.SetActive(true);
    }

    private void OnDestroy()
    {
        if (gameManager != null)
            gameManager.OnScoreChanged -= UpdateScore;
            gameManager.OnGameOver -= HandleGameOver;
    }


    private void Update()
    {
        if (gameManager.CurrentState == GameState.Playing) 
        {
            UpdateSpeed(gameManager.CurrentSpeed);
        }
    }

    private void UpdateScore(int score)
    {
        scoreText.text = $"Очки: {score}";
    }

    private void UpdateSpeed(float speed)
    {
        float kmh = speed * speedToKmhMultiplier;
        speedText.text = $"{kmh:F0} км/ч"; 
    }

    private void HandleGameOver(GameResult result)
    {
        if (hudPanel != null)
            hudPanel.SetActive(false);
        else
        {
            scoreText.gameObject.SetActive(false);
            speedText.gameObject.SetActive(false);
        }
    }
}
