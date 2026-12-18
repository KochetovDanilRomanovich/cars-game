using UnityEngine;
using TMPro;
using VContainer;

public class InGameHUD : MonoBehaviour
{
    [Header("UI Элементы")]
    [SerializeField] private GameObject hudPanel; 
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI speedText;
    
    [Header("Настройки скорости")]
    [SerializeField] private float speedToKmhMultiplier = 3.6f;

    private GameManager _gameManager;

    [Inject]
    public void Construct(GameManager gameManager)
    {
        _gameManager = gameManager;

        _gameManager.OnScoreChanged += UpdateScore;
        _gameManager.OnGameOver += HandleGameOver;
    }

    private void Start()
    {
        UpdateScore(_gameManager.CurrentScore);
        if (hudPanel != null) hudPanel.SetActive(true);
    }

    private void OnDestroy()
    {
        if (_gameManager != null)
        {
            _gameManager.OnScoreChanged -= UpdateScore;
            _gameManager.OnGameOver -= HandleGameOver;
        }
    }

    private void Update()
    {
        if (_gameManager.CurrentState == GameState.Playing) 
        {
            UpdateSpeed(_gameManager.CurrentSpeed);
        }
    }

    private void UpdateScore(int score)
    {
        scoreText.text = $"Score: {score}";
    }

    private void UpdateSpeed(float speed)
    {
        float kmh = speed * speedToKmhMultiplier;
        speedText.text = $"{kmh:F0} km/h"; 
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