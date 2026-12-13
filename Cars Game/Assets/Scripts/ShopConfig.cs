using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ShopConfig", menuName = "Game/Shop Config")]
public class ShopConfig : ScriptableObject
{
    public List<CarData> AllCars = new List<CarData>();
}