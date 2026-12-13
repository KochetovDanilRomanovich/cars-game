using UnityEngine;

[CreateAssetMenu(fileName = "TrafficConfig", menuName = "Game/Traffic Config")]
public class TrafficConfig : ScriptableObject
{
    public TrafficCar CarPrefab;
    public int PoolSize = 20;
    public float RoadWidth = 10f;
    public int LaneCount = 4;
    public int OncomingLaneCount = 2;
    public float SpawnYOffset = 1f;
    public float SpawnAheadDistance = 120f;
    public float DespawnBehindDistance = 30f;
    public float DespawnAheadDistance = 150f;
    public AnimationCurve CarSpacingCurve = AnimationCurve.Linear(0f, 60f, 5f, 25f);
    public AnimationCurve SpeedMultiplierCurve = AnimationCurve.Linear(0f, 1f, 5f, 1.6f);
    public float MinCarSpacing = 18f;
}