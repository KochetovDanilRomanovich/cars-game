using UnityEngine;
using System.Collections.Generic;
using VContainer;

public class GarageSpawner : MonoBehaviour
{
    [Header("Настройки гаража")]
    [SerializeField] private float radius = 5f;
    [SerializeField] private float carRotationSpeed = 20f; 

    public List<Transform> SpawnedCars { get; private set; } = new List<Transform>();

    private ShopConfig _shopConfig;

    [Inject]
    public void Construct(ShopConfig shopConfig)
    {
        _shopConfig = shopConfig;
    }

    private void Start()
    {
        var allCars = _shopConfig.AllCars; 
        if (allCars == null || allCars.Count == 0) return;

        float angleStep = 360f / allCars.Count;

        for (int i = 0; i < allCars.Count; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector3 position = new Vector3(Mathf.Sin(angle) * radius, 0, Mathf.Cos(angle) * radius);
            
            GameObject car = Instantiate(allCars[i].Prefab, transform.position + position, Quaternion.LookRotation(-position));
            
            DisableGameplayScripts(car);
            SpawnedCars.Add(car.transform);
            
            var rotator = car.AddComponent<MenuCarRotator>();
            rotator.RotationSpeed = carRotationSpeed;
        }
    }

    private void DisableGameplayScripts(GameObject car)
    {
        if (car.TryGetComponent<PlayerMovement>(out var playerMovement)) playerMovement.enabled = false;
        if (car.TryGetComponent<PlayerInput>(out var playerInput)) playerInput.enabled = false;
        if (car.TryGetComponent<TrafficCar>(out var trafficCar)) trafficCar.enabled = false;

        if (car.TryGetComponent<Rigidbody>(out var rb)) 
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }
}

public class MenuCarRotator : MonoBehaviour
{
    public float RotationSpeed = 10f;
    private void Update()
    {
        transform.Rotate(Vector3.up, RotationSpeed * Time.deltaTime);
    }
}