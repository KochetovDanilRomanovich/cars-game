using UnityEngine;
using VContainer;

public class TrafficCar : MonoBehaviour
{
    [Header("Скорости (попутные)")]
    [SerializeField] private float sameDirectionMinSpeed = 8f;
    [SerializeField] private float sameDirectionMaxSpeed = 14f;

    [Header("Скорости (встречные)")]
    [SerializeField] private float oncomingMinSpeed = 4f;
    [SerializeField] private float oncomingMaxSpeed = 8f;

    [Header("Поведение")]
    [SerializeField] private float checkDistance = 7f;
    [SerializeField] private float brakeSpeed = 25f;  
    [SerializeField] private float accelerateSpeed = 3f; 

    [Inject]
    public void InjectDependencies(TrafficManager manager)
    {
        _manager = manager;
    }

    private float _currentSpeed;
    private float _targetSpeed;
    private float _direction;
    private TrafficManager _manager;

    public float Direction => _direction;

    public void Initialize(float direction, float speedMultiplier = 1f)
    {
        _direction = direction;
    
        _targetSpeed = direction < 0
            ? Random.Range(oncomingMinSpeed, oncomingMaxSpeed) * speedMultiplier
            : Random.Range(sameDirectionMinSpeed, sameDirectionMaxSpeed) * speedMultiplier;
    
        _currentSpeed = _targetSpeed;
    
        transform.rotation = direction > 0
            ? Quaternion.identity
            : Quaternion.Euler(0f, 180f, 0f);
    }

    private void Update()
    {
        if (_manager == null) return;

        UpdateSpeed();
        transform.position += transform.forward * _currentSpeed * Time.deltaTime;
        CheckDespawn();
    }

    private void UpdateSpeed()
    {
        bool carAhead = IsCarAhead();

        if (carAhead)
            _currentSpeed = Mathf.MoveTowards(_currentSpeed, 0f, brakeSpeed * Time.deltaTime);
        else
            _currentSpeed = Mathf.MoveTowards(_currentSpeed, _targetSpeed, accelerateSpeed * Time.deltaTime);
    }

    private bool IsCarAhead()
    {
        Vector3 origin = transform.position + transform.forward * 1.5f + Vector3.up * 0.5f;

        RaycastHit[] hits = Physics.RaycastAll(origin, transform.forward, checkDistance);
        foreach (var hit in hits)
        {
            if (hit.collider.TryGetComponent<TrafficCar>(out var other) && other != this)
            {
                if (other.Direction == _direction)
                    return true;
            }
        }
        return false;
    }

    private void CheckDespawn()
    {
        if (_manager == null) return;

        float playerZ = _manager.PlayerZPosition;
        float z = transform.position.z;

        if (z < playerZ - _manager.DespawnBehindDistance)
        {
            if (_direction > 0 && z < playerZ)
                _manager.NotifyOvertake();

            _manager.ReturnToPool(this);
            return;
        }

        if (z > playerZ + _manager.DespawnAheadDistance)
        {
            _manager.ReturnToPool(this);
        }
    }
}