using UnityEngine;

public class LaneSpawner
{
    private readonly float _laneX;
    private readonly bool _isOncoming;
    private readonly TrafficManager _manager;
    
    private float _nextSpawnZ;
    private bool _initialized;

    public LaneSpawner(float laneX, bool isOncoming, TrafficManager manager)
    {
        _laneX = laneX;
        _isOncoming = isOncoming;
        _manager = manager;
    }

    public void Tick(float carSpacing, float speedMultiplier)
    {
        float playerZ = _manager.PlayerZPosition;
        float targetZ = playerZ + _manager.SpawnAheadDistance;

        if (!_initialized)
        {
            _nextSpawnZ = playerZ + Random.Range(30f, _manager.SpawnAheadDistance);
            _initialized = true;
        }

        while (_nextSpawnZ < targetZ)
        {
            if (_manager.IsLaneFree(_laneX, _nextSpawnZ))
            {
                SpawnCar(speedMultiplier);

                float jitter = Random.Range(0.6f, 1.4f);
                _nextSpawnZ += carSpacing * jitter;
            }
            else
            {
                _nextSpawnZ += 5f;
            }
        }
    }

    private void SpawnCar(float speedMultiplier)
    {
        TrafficCar car = _manager.GetFromPool();
        car.transform.position = new Vector3(_laneX, _manager.SpawnYOffset, _nextSpawnZ);
        car.Initialize(_manager, _isOncoming ? -1f : 1f, speedMultiplier);
    }
}