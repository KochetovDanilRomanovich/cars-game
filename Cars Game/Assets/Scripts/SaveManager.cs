using UnityEngine;

public class SaveManager
{
    private const string CoinsKey = "TotalCoins";
    private const string SelectedCarKey = "SelectedCarId";
    private const string UnlockedCarsKey = "UnlockedCars_";

    public int GetCoins() => PlayerPrefs.GetInt(CoinsKey, 0);

    public bool TrySpendCoins(int amount)
    {
        int current = GetCoins();
        if (current >= amount)
        {
            PlayerPrefs.SetInt(CoinsKey, current - amount);
            PlayerPrefs.Save();
            return true;
        }
        return false;
    }

    public void AddCoins(int amount)
    {
        PlayerPrefs.SetInt(CoinsKey, GetCoins() + amount);
        PlayerPrefs.Save();
    }

    public bool IsCarUnlocked(string carId) => PlayerPrefs.GetInt(UnlockedCarsKey + carId, 0) == 1;

    public void UnlockCar(string carId)
    {
        PlayerPrefs.SetInt(UnlockedCarsKey + carId, 1);
        PlayerPrefs.Save();
    }

    public void SelectCar(string carId)
    {
        PlayerPrefs.SetString(SelectedCarKey, carId);
        PlayerPrefs.Save();
    }

    public string GetSelectedCarId() => PlayerPrefs.GetString(SelectedCarKey, "car_default");
}