using UnityEngine;
using System.Collections.Generic;
using System;

public class RoadSpawner : MonoBehaviour
{
    [Header("Настройки")]           
    [SerializeField] private GameObject roadPrefab;         
    [SerializeField] private int initialSegments = 6;       
    [SerializeField] private float segmentLength = 20f;     


    private Transform player;
    private Queue<GameObject> _roadQueue = new Queue<GameObject>();
    private float _spawnZPosition = 0f;

    private void Start()
    {
        for (int i = 0; i < initialSegments; i++)
        {
            SpawnRoadSegment();
        }
    }

    private void Update()
    {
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

        public void SetPlayer(Transform playerTransform)
    {
        player = playerTransform;
    }
}