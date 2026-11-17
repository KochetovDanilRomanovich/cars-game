using UnityEngine;
using System;

public class PlayerCollision : MonoBehaviour
{
    public event Action OnPlayerCrashed;
    private bool _hasCrashed;

    private void OnTriggerEnter(Collider other)
    {
        if (_hasCrashed) return;
        
        if (other.TryGetComponent<TrafficCar>(out _))
        {
            _hasCrashed = true;
            OnPlayerCrashed?.Invoke();
        }
    }
}