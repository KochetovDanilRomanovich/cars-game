using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private CarFactory carFactory;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private RoadSpawner roadSpawner;

    private void Start()
    {
        GameObject playerObj = carFactory.SpawnSelectedCar();
        
        cameraController.SetTarget(playerObj.transform);

        gameManager.SetPlayer(playerObj.transform);

        roadSpawner.SetPlayer(playerObj.transform);
    }
}