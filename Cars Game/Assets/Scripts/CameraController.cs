using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Настройки")]          
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -7f);
    [SerializeField] private Vector3 cameraRotation = new Vector3(30f, 0f, 0f);
    [SerializeField] private float followSpeed = 5f;

    private Transform target;


    private ICameraMode _currentMode;
    private ICameraMode _followMode;
    private ICameraMode _fixedXMode;

    private void Start()
    {
        _followMode = new FollowCameraMode();
        _fixedXMode = new FixedXFollowCameraMode();
        _currentMode = _followMode;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Quaternion rotation = Quaternion.Euler(cameraRotation);

        _currentMode.UpdateCamera(transform, target, offset, rotation, followSpeed);

        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
        {
            _currentMode = (_currentMode == _followMode) ? _fixedXMode : _followMode;
            Debug.Log($"Режим камеры: {_currentMode.GetType().Name}");
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}