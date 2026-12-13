using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;
using VContainer;

public class ShopManager : MonoBehaviour
{

    public event Action<CarData,bool> OnCarSelectedForView;
    public event Action<int> OnCoinsChanged;

    public event Action OnNotEnoughCoins;

    public event Action<int> OnCarIndexChanged;

    public int CurrentCarIndex { get; private set; } = 0;

    private SaveManager _saveManager;
    private List<CarData> _allCars;

    [Inject]
    public void Construct(SaveManager saveManager, ShopConfig shopConfig)
    {
        _saveManager = saveManager;
        _allCars = shopConfig.AllCars;
    }

    private void Start()
    {
        string lastPlayedId = _saveManager.GetSelectedCarId();
        int foundIndex = _allCars.FindIndex(car => car.Id == lastPlayedId);
        
        if (foundIndex != -1) 
            CurrentCarIndex = foundIndex;

        ForceUpdateUI();
    }

    public void NextCar()
    {
        CurrentCarIndex = (CurrentCarIndex + 1) % _allCars.Count;
        UpdateUI();
    }

    public void PreviousCar()
    {
        CurrentCarIndex--;
        if (CurrentCarIndex < 0) CurrentCarIndex = _allCars.Count - 1;
        UpdateUI();
    }

    public void BuyCurrentCar()
    {
        CarData car = _allCars[CurrentCarIndex];
        
        if (_saveManager.IsCarUnlocked(car.Id)) return;

        if (_saveManager.TrySpendCoins(car.Price))
        {
            _saveManager.UnlockCar(car.Id);
            OnCoinsChanged?.Invoke(_saveManager.GetCoins());
            UpdateUI();
        }
        else
        {
            OnNotEnoughCoins?.Invoke();
        }
    }

    public void PlayCurrentCar()
    {
        CarData car = _allCars[CurrentCarIndex];
        if (!_saveManager.IsCarUnlocked(car.Id)) return;

        _saveManager.SelectCar(car.Id);
        SceneManager.LoadScene("GameScene");
    }

    public void ForceUpdateUI()
    {
        OnCoinsChanged?.Invoke(_saveManager.GetCoins());
        UpdateUI();
    }

    private void UpdateUI()
    {
        CarData car = _allCars[CurrentCarIndex];
        bool isUnlocked = _saveManager.IsCarUnlocked(car.Id);

        OnCarSelectedForView?.Invoke(car, isUnlocked);
        OnCarIndexChanged?.Invoke(CurrentCarIndex);
    }
}