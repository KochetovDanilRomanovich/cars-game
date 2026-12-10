using UnityEngine;

public static class SaveManager
{
    private const string CoinsKey = "TotalCoins";
    private const string SelectedCarKey = "SelectedCarId";
    private const string UnlockedCarsKey = "UnlockedCars_";

    public static int GetCoins() => PlayerPrefs.GetInt(CoinsKey, 0);

    public static bool TrySpendCoins(int amount)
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

    public static void AddCoins(int amount)
    {
        PlayerPrefs.SetInt(CoinsKey, GetCoins() + amount);
        PlayerPrefs.Save();
    }

    public static bool IsCarUnlocked(string carId)
    {
        return PlayerPrefs.GetInt(UnlockedCarsKey + carId, 0) == 1;
    }

    public static void UnlockCar(string carId)
    {
        PlayerPrefs.SetInt(UnlockedCarsKey + carId, 1);
        PlayerPrefs.Save();
    }

    public static void SelectCar(string carId)
    {
        PlayerPrefs.SetString(SelectedCarKey, carId);
        PlayerPrefs.Save();
    }

    public static string GetSelectedCarId()
    {
        return PlayerPrefs.GetString(SelectedCarKey, "car_default"); 
    }
}