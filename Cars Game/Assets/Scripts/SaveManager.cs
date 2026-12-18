using System;
using System.Collections.Generic;
using UnityEngine;

public class SaveManager : IDisposable
{
    private const string SaveKey = "CarsGame.Save";
    private const string DefaultSelectedCarId = "car_1";

    private readonly SaveData _data;
    private bool _isDirty;

    public SaveManager()
    {
        _data = Load();
        Application.quitting += Save;
    }
    private static SaveData Load()
    {
        string json = PlayerPrefs.GetString(SaveKey, string.Empty);

        if (string.IsNullOrEmpty(json))
            return new SaveData { SelectedCarId = DefaultSelectedCarId };

        SaveData data = null;
        try
        {
            data = JsonUtility.FromJson<SaveData>(json);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Не удалось прочитать сохранение: {e.Message}");
        }

        if (data == null)
            return new SaveData { SelectedCarId = DefaultSelectedCarId };

        if (data.UnlockedCars == null)
            data.UnlockedCars = new List<string>();

        if (string.IsNullOrEmpty(data.SelectedCarId))
            data.SelectedCarId = DefaultSelectedCarId;

        return data;
    }

    public void Save()
    {
        if (!_isDirty) return;

        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(_data));
        PlayerPrefs.Save();
        _isDirty = false;
    }

    public void Dispose()
    {
        Application.quitting -= Save;
        Save();
    }

    public int GetCoins() => _data.Coins;

    public bool TrySpendCoins(int amount)
    {
        if (amount < 0 || _data.Coins < amount) return false;

        _data.Coins -= amount;
        _isDirty = true;
        return true;
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;

        _data.Coins += amount;
        _isDirty = true;
    }

    public bool IsCarUnlocked(string carId) => _data.UnlockedCars.Contains(carId);

    public void UnlockCar(string carId)
    {
        if (string.IsNullOrEmpty(carId) || _data.UnlockedCars.Contains(carId)) return;

        _data.UnlockedCars.Add(carId);
        _isDirty = true;
    }

    public void SelectCar(string carId)
    {
        if (string.IsNullOrEmpty(carId)) return;

        _data.SelectedCarId = carId;
        _isDirty = true;
    }

    public string GetSelectedCarId() => _data.SelectedCarId;
}
