using UnityEngine;
using System.Collections.Generic;
using VContainer;

public class RoadSpawner : MonoBehaviour
{
    [Header("Настройки")]           
    [SerializeField] private GameObject roadPrefab;         
    [SerializeField] private int initialSegments = 6;       
    [SerializeField] private float segmentLength = 20f;     

    private PlayerContext _playerContext;
    private Queue<GameObject> _roadQueue = new Queue<GameObject>();
    private float _spawnZPosition = 0f;

    [Inject]
    public void Construct(PlayerContext playerContext)
    {
        _playerContext = playerContext;
    }

    private void Start()
    {
        for (int i = 0; i < initialSegments; i++)
        {
            SpawnRoadSegment();
        }
    }

    private void Update()
    {
        Transform player = _playerContext.PlayerTransform;
        
        if (player == null) return;
        
        if (player.position.z + (segmentLength * 2) > _spawnZPosition)
        {
            RecycleRoadSegment();
        }
    }

    private void SpawnRoadSegment()
    {
        GameObject road = Instantiate(roadPrefab, new Vector3(0, 0, _spawnZPosition), Quaternion.identity);
        _roadQueue.Enqueue(road);
        _spawnZPosition += segmentLength;
    }

    private void RecycleRoadSegment()
    {
        GameObject oldRoad = _roadQueue.Dequeue();
        Vector3 newPos = new Vector3(0, 0, _spawnZPosition);
        oldRoad.transform.position = newPos;
        _roadQueue.Enqueue(oldRoad);
        
        _spawnZPosition += segmentLength;
    }
}