using UnityEngine;
using System;
using VContainer;

public enum GameState { Playing, GameOver }

public struct GameResult
{
    public int Score;
    public int Coins;
    public float Time;
}

public class GameManager : MonoBehaviour
{
    [Header("Настройки очков")]
    [SerializeField] private float pointsPerUnit = 2f;
    [SerializeField] private float speedBonusThreshold = 25f;
    [SerializeField] private float speedBonusMultiplier = 1.5f;
    [SerializeField] private int overtakeBonus = 50;
    
    [Header("Экономика")]
    [SerializeField] private int scorePerCoin = 100;

    public event Action<int> OnScoreChanged;
    public event Action<GameResult> OnGameOver;
    public event Action OnGameStarted;   

    public GameState CurrentState { get; private set; } = GameState.Playing;
    public int CurrentScore => Mathf.FloorToInt(_accumulatedScore);

    private TrafficManager _trafficManager;
    private SaveManager _saveManager;
    
    private Transform player;
    private PlayerCollision playerCollision;
    private PlayerMovement playerMovement; 
    private float _accumulatedScore;
    private float _lastPlayerZ;
    private float _elapsedTime;
    private int _lastDisplayedScore;

    public float CurrentSpeed => playerMovement != null ? playerMovement.CurrentSpeed : 0f;

    [Inject]
    public void Construct(TrafficManager trafficManager, SaveManager saveManager)
    {
        _trafficManager = trafficManager;
        _saveManager = saveManager;
    }

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void Start()
    {
        if (_trafficManager != null)
            _trafficManager.OnCarOvertaken += HandleOvertake;
    }

    public void SetPlayer(Transform playerTransform)
    {
        player = playerTransform;
        playerCollision = player.GetComponent<PlayerCollision>();
        playerMovement = player.GetComponent<PlayerMovement>();

        if (playerCollision != null)
            playerCollision.OnPlayerCrashed += HandleCrash;

        if (_trafficManager != null)
            _trafficManager.SetPlayer(player);

        _lastPlayerZ = player.position.z;
        OnGameStarted?.Invoke();
    }

    private void OnDestroy()
    {
        if (playerCollision != null)
            playerCollision.OnPlayerCrashed -= HandleCrash;
        if (_trafficManager != null)
            _trafficManager.OnCarOvertaken -= HandleOvertake;
    }

    private void Update()
    {
        if (CurrentState != GameState.Playing || player == null) return;

        _elapsedTime += Time.deltaTime;
        AccumulateDistanceScore();
    }

    private void AccumulateDistanceScore()
    {
        float deltaZ = player.position.z - _lastPlayerZ;
        _lastPlayerZ = player.position.z;

        if (deltaZ <= 0) return;

        float safeDeltaTime = Mathf.Max(Time.deltaTime, 0.0001f);
        float speed = deltaZ / safeDeltaTime;
        float points = deltaZ * pointsPerUnit;

        if (speed > speedBonusThreshold)
            points *= speedBonusMultiplier;

        _accumulatedScore += points;

        if (float.IsNaN(_accumulatedScore) || float.IsInfinity(_accumulatedScore))
            _accumulatedScore = 0;

        TryNotifyScoreChanged();
    }

    private void TryNotifyScoreChanged()
    {
        int displayScore = CurrentScore;
        if (displayScore != _lastDisplayedScore)
        {
            _lastDisplayedScore = displayScore;
            OnScoreChanged?.Invoke(displayScore);
        }
    }

    private void HandleOvertake()
    {
        if (CurrentState != GameState.Playing) return;
        _accumulatedScore += overtakeBonus;
        TryNotifyScoreChanged();
    }

    private void HandleCrash()
    {
        if (CurrentState != GameState.Playing) return;

        CurrentState = GameState.GameOver;
        Time.timeScale = 0f;

        int finalScore = CurrentScore;
        int earnedCoins = Mathf.Max(0, finalScore / scorePerCoin);
        
        _saveManager.AddCoins(earnedCoins);

        var result = new GameResult
        {
            Score = finalScore,
            Coins = earnedCoins,
            Time = _elapsedTime
        };
        OnGameOver?.Invoke(result);
    }
}