using UnityEngine;
using System.Collections.Generic;

public class CarFactory : MonoBehaviour
{
    [Header("Все возможные конфигурации машин")]
    [SerializeField] private List<CarData> allCarData;
    
    [Header("Точка спавна")]
    [SerializeField] private Transform spawnPoint;

    public GameObject SpawnSelectedCar()
    {
        string selectedId = SaveManager.GetSelectedCarId();

        CarData selectedData = allCarData.Find(car => car.Id == selectedId);

        if (selectedData == null) 
            selectedData = allCarData[0];

        GameObject carInstance = Instantiate(selectedData.Prefab, spawnPoint.position, spawnPoint.rotation);
        
        return carInstance;
    }
}