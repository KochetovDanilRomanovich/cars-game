using UnityEngine;

[CreateAssetMenu(fileName = "NewCar", menuName = "Game/Car Data")]
public class CarData : ScriptableObject
{
    [Header("Идентификация")]
    public string Id;
    public string DisplayName;
    
    [Header("Визуал и Экономика")]
    public GameObject Prefab;
    public int Price;
    
    [Header("Характеристики (для тюнинга)")]
    public float MaxSpeed = 20f;
    public float Acceleration = 15f;
}
