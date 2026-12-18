using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public int Coins;

    public string SelectedCarId = "car_1";

    public List<string> UnlockedCars = new List<string>();
}