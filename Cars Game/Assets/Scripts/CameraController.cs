using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

public class CameraController : MonoBehaviour
{
    [Header("Настройки")]          
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -7f);
    [SerializeField] private Vector3 cameraRotation = new Vector3(30f, 0f, 0f);
    [SerializeField] private float followSpeed = 5f;

    private PlayerContext _playerContext;
    private ICameraMode _currentMode;
    private ICameraMode _followMode;
    private ICameraMode _fixedXMode;

    [Inject]
    public void Construct(PlayerContext playerContext)
    {
        _playerContext = playerContext;
    }

    private void Start()
    {
        _followMode = new FollowCameraMode();
        _fixedXMode = new FixedXFollowCameraMode();
        _currentMode = _followMode;
    }

    private void LateUpdate()
    {
        Transform target = _playerContext.PlayerTransform;
        if (target == null) return;

        Quaternion rotation = Quaternion.Euler(cameraRotation);

        _currentMode.UpdateCamera(transform, target, offset, rotation, followSpeed);

        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
        {
            _currentMode = (_currentMode == _followMode) ? _fixedXMode : _followMode;
            Debug.Log($"Режим камеры: {_currentMode.GetType().Name}");
        }
    }
}