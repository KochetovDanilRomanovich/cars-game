using UnityEngine;
using VContainer;

public class CarFactory : MonoBehaviour
{
    [Header("Точка спавна")]
    [SerializeField] private Transform spawnPoint;

    private ShopConfig _shopConfig;
    private SaveManager _saveManager;

    [Inject]
    public void Construct(ShopConfig shopConfig, SaveManager saveManager)
    {
        _shopConfig = shopConfig;
        _saveManager = saveManager;
    }

    public GameObject SpawnSelectedCar()
    {
        string selectedId = _saveManager.GetSelectedCarId();

        CarData selectedData = _shopConfig.AllCars.Find(car => car.Id == selectedId);

        if (selectedData == null) 
            selectedData = _shopConfig.AllCars[0];

        GameObject carInstance = Instantiate(selectedData.Prefab, spawnPoint.position, spawnPoint.rotation);
        if (carInstance.TryGetComponent<PlayerMovement>(out var movement))
            movement.Setup(selectedData);
        return carInstance;
    }
}