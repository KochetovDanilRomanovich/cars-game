using UnityEngine;
using VContainer;

public class GameBootstrap : MonoBehaviour
{
    [SerializeField] private CarFactory carFactory;
    [SerializeField] private GameManager gameManager;
    
    [Inject] private PlayerContext _playerContext; 

    private void Start()
    {
        GameObject playerObj = carFactory.SpawnSelectedCar();

        _playerContext.PlayerTransform = playerObj.transform;

        gameManager.SetPlayer(playerObj.transform);
    }
}