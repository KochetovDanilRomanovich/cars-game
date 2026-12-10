using UnityEngine;
using System.Collections.Generic;
using System;

public class TrafficManager : MonoBehaviour
{
    [Header("Ссылки")]
    private Transform player; 
    [SerializeField] private TrafficCar carPrefab;

    [Header("Пул")]
    [SerializeField] private int poolSize = 40;

    [Header("Дорога")]
    [SerializeField] private float roadWidth = 10f;
    [SerializeField] private int laneCount = 4;
    [SerializeField] private int oncomingLaneCount = 2;
    [SerializeField] private float spawnYOffset = 0.5f;

    [Header("Расстояния")]
    [SerializeField] private float spawnAheadDistance = 120f;
    [SerializeField] private float despawnBehindDistance = 30f;
    [SerializeField] private float despawnAheadDistance = 150f;

    [Header("Сложность (X = км, Y = значение)")]
    [Tooltip("Расстояние между машинами в одной полосе. Меньше = плотнее.")]
    [SerializeField] private AnimationCurve carSpacingCurve = AnimationCurve.Linear(0f, 60f, 5f, 25f);
    
    [Tooltip("Множитель скорости трафика. Больше = быстрее.")]
    [SerializeField] private AnimationCurve speedMultiplierCurve = AnimationCurve.Linear(0f, 1f, 5f, 1.6f);
    
    [Tooltip("Минимальный интервал между машинами (защита от затора).")]
    [SerializeField] private float minCarSpacing = 18f;

    public event Action OnCarOvertaken;

    private List<LaneSpawner> _laneSpawners = new List<LaneSpawner>();
    private Queue<TrafficCar> _pool = new Queue<TrafficCar>();

    public float PlayerZPosition => player != null ? player.position.z : 0f;
    public float DespawnBehindDistance => despawnBehindDistance;
    public float DespawnAheadDistance => despawnAheadDistance;
    public float SpawnAheadDistance => spawnAheadDistance;
    public float SpawnYOffset => spawnYOffset;

    private void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            TrafficCar car = Instantiate(carPrefab, transform);
            car.gameObject.SetActive(false);
            _pool.Enqueue(car);
        }

        for (int i = 0; i < laneCount; i++)
        {
            bool isOncoming = i < oncomingLaneCount;
            float laneX = GetLaneX(i);
            _laneSpawners.Add(new LaneSpawner(laneX, isOncoming, this));
        }
    }

    private void Update()
    {
        if (player == null) return;

        float distanceKm = Mathf.Max(0, player.position.z) / 1000f;
        float carSpacing = Mathf.Max(minCarSpacing, carSpacingCurve.Evaluate(distanceKm));
        float speedMultiplier = speedMultiplierCurve.Evaluate(distanceKm);

        foreach (var spawner in _laneSpawners)
            spawner.Tick(carSpacing, speedMultiplier);
    }

    public TrafficCar GetFromPool()
    {
        if (_pool.Count > 0)
        {
            TrafficCar car = _pool.Dequeue();
            car.gameObject.SetActive(true);
            return car;
        }
        return Instantiate(carPrefab, transform);
    }

    public void ReturnToPool(TrafficCar car)
    {
        car.gameObject.SetActive(false);
        _pool.Enqueue(car);
    }

    public float GetLaneX(int laneIndex)
    {
        float laneWidth = roadWidth / laneCount;
        return -roadWidth / 2f + (laneIndex + 0.5f) * laneWidth;
    }

    public bool IsLaneFree(float laneX, float z)
    {
        Vector3 pos = new Vector3(laneX, spawnYOffset, z);
        Vector3 halfExtents = new Vector3(roadWidth / laneCount * 0.5f, 1f, 6f);
        Collider[] hits = Physics.OverlapBox(pos, halfExtents);
        foreach (var hit in hits)
            if (hit.TryGetComponent<TrafficCar>(out _))
                return false;
        return true;
    }

    public void NotifyOvertake()
    {
        OnCarOvertaken?.Invoke();
    }

    public void SetPlayer(Transform playerTransform)
    {
    player = playerTransform;
    }
}