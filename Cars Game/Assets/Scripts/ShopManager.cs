using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;

public class ShopManager : MonoBehaviour
{
    [Header("База данных всех машин")]
    [SerializeField] private List<CarData> allCars;

    public event Action<CarData,bool> OnCarSelectedForView;
    public event Action<int> OnCoinsChanged;

    public event Action OnNotEnoughCoins;

    public event Action<int> OnCarIndexChanged;

    public int CurrentCarIndex { get; private set; } = 0;

    private void Start()
    {
        string lastPlayedId = SaveManager.GetSelectedCarId();
        int foundIndex = allCars.FindIndex(car => car.Id == lastPlayedId);
        
        if (foundIndex != -1) 
            CurrentCarIndex = foundIndex;

        ForceUpdateUI();
    }

    public void NextCar()
    {
        CurrentCarIndex = (CurrentCarIndex + 1) % allCars.Count;
        UpdateUI();
    }

    public void PreviousCar()
    {
        CurrentCarIndex--;
        if (CurrentCarIndex < 0) CurrentCarIndex = allCars.Count - 1;
        UpdateUI();
    }

    public void BuyCurrentCar()
    {
        CarData car = allCars[CurrentCarIndex];
        
        if (SaveManager.IsCarUnlocked(car.Id)) return;

        if (SaveManager.TrySpendCoins(car.Price))
        {
            SaveManager.UnlockCar(car.Id);
            OnCoinsChanged?.Invoke(SaveManager.GetCoins());
            UpdateUI();
        }
        else
        {
            OnNotEnoughCoins?.Invoke();
        }
    }

    public void PlayCurrentCar()
    {
        CarData car = allCars[CurrentCarIndex];
        
        if (!SaveManager.IsCarUnlocked(car.Id)) return;

        SaveManager.SelectCar(car.Id);
        SceneManager.LoadScene("GameScene");
    }

    private void UpdateUI()
    {
        CarData car = allCars[CurrentCarIndex];
        bool isUnlocked = SaveManager.IsCarUnlocked(car.Id);
        bool isSelected = SaveManager.GetSelectedCarId() == car.Id;

        OnCarSelectedForView?.Invoke(car, isUnlocked);
        OnCarIndexChanged?.Invoke(CurrentCarIndex);
    }

        public void ForceUpdateUI()
    {
        OnCoinsChanged?.Invoke(SaveManager.GetCoins());
        UpdateUI();
    }
}