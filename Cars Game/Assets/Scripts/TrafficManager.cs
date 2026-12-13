using UnityEngine;
using System.Collections.Generic;
using System;
using VContainer;

public class TrafficManager : MonoBehaviour
{
    private TrafficConfig config;

    private Transform player; 

    [Inject] private IObjectResolver _container;

    public event Action OnCarOvertaken;

    private List<LaneSpawner> _laneSpawners = new List<LaneSpawner>();
    private Queue<TrafficCar> _pool = new Queue<TrafficCar>();

    public float PlayerZPosition => player != null ? player.position.z : 0f;
    public float DespawnBehindDistance => config.DespawnBehindDistance;
    public float DespawnAheadDistance => config.DespawnAheadDistance;
    public float SpawnAheadDistance => config.SpawnAheadDistance;
    public float SpawnYOffset => config.SpawnYOffset;
    public float RoadWidth => config.RoadWidth;
    public int LaneCount => config.LaneCount;

    [Inject]
    public void Construct(TrafficConfig trafficConfig, PlayerContext playerContext) 
    {
        player = playerContext.PlayerTransform;
        config = trafficConfig;
    }

    private void Start()
    {
        for (int i = 0; i < config.PoolSize; i++)
        {
            TrafficCar car = Instantiate(config.CarPrefab, transform);
            _container.Inject(car);
            car.gameObject.SetActive(false);
            _pool.Enqueue(car);
        }

        for (int i = 0; i < config.LaneCount; i++)
        {
            bool isOncoming = i < config.OncomingLaneCount;
            float laneX = GetLaneX(i);
            _laneSpawners.Add(new LaneSpawner(laneX, isOncoming, this));
        }
    }

    private void Update()
    {
        if (player == null) return;

        float distanceKm = Mathf.Max(0, player.position.z) / 1000f;
        float carSpacing = Mathf.Max(config.MinCarSpacing, config.CarSpacingCurve.Evaluate(distanceKm));
        float speedMultiplier = config.SpeedMultiplierCurve.Evaluate(distanceKm);

        foreach (var spawner in _laneSpawners)
            spawner.Tick(carSpacing, speedMultiplier);
    }

    public TrafficCar GetFromPool()
    {
        if (_pool.Count > 0)
        {
            TrafficCar car = _pool.Dequeue();
            car.gameObject.SetActive(true);
            _container.Inject(car);
            return car;
        }
        return Instantiate(config.CarPrefab, transform);
    }

    public void ReturnToPool(TrafficCar car)
    {
        car.gameObject.SetActive(false);
        _pool.Enqueue(car);
    }

    public float GetLaneX(int laneIndex)
    {
        float laneWidth = RoadWidth / LaneCount;
        return -RoadWidth / 2f + (laneIndex + 0.5f) * laneWidth;
    }

    public bool IsLaneFree(float laneX, float z)
    {
        Vector3 pos = new Vector3(laneX, SpawnYOffset, z);
        Vector3 halfExtents = new Vector3(RoadWidth / LaneCount * 0.5f, 1f, 6f);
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