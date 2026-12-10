using UnityEngine;
using System.Collections.Generic;

public class MenuCameraController : MonoBehaviour
{
    private List<Transform> _targets;
    private int _currentIndex = 0;

    public void Setup(List<Transform> targets)
    {
        _targets = targets;
        if (_targets.Count > 0)
        {
            LookAtTarget(_targets[0], true); 
        }
    }

    public void SetTarget(int index)
    {
        if (_targets == null || index < 0 || index >= _targets.Count) return;
        _currentIndex = index;
    }

    private void LateUpdate()
    {
        if (_targets == null || _targets.Count == 0) return;
        
        LookAtTarget(_targets[_currentIndex], false);
    }

    private void LookAtTarget(Transform target, bool immediate)
    {
        Vector3 direction = target.position - transform.position;
        
        direction.y = 0; 
        
        if (direction == Vector3.zero) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        if (immediate)
            transform.rotation = targetRotation;
        else
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
    }
}