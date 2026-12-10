using UnityEngine;

[RequireComponent(typeof(PlayerInput), typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Настройки движения")]
    [SerializeField] private float forwardSpeed = 20f;   
    [SerializeField] private float acceleration = 15f; 
    [SerializeField] private float steerSpeed = 15f;    
    [SerializeField] private float maxLateralPosition = 5f; 

    [Header("Плавность (Smoothing)")]
    [SerializeField] private float steerAcceleration = 5f; 

    private PlayerInput _input;
    private Rigidbody _rb;
    private float _currentSpeed;
    public float CurrentSpeed => _currentSpeed;
    private float _smoothedInputX;

    private void Awake()
    {
        _input = GetComponent<PlayerInput>();
        _rb = GetComponent<Rigidbody>();
        _rb.isKinematic = true;
        _rb.interpolation = RigidbodyInterpolation.Interpolate; 
        _currentSpeed = forwardSpeed;
    }

    private void FixedUpdate()
    {
        float inputY = _input.MoveInput.y;
        _currentSpeed = Mathf.MoveTowards(_currentSpeed, forwardSpeed + (inputY * acceleration), acceleration * Time.fixedDeltaTime);

        float targetInputX = _input.MoveInput.x;

        _smoothedInputX = Mathf.MoveTowards(_smoothedInputX, targetInputX, steerAcceleration * Time.fixedDeltaTime);

        Vector3 lateralMove = transform.right * _smoothedInputX * steerSpeed * Time.fixedDeltaTime;

        Vector3 forwardMove = transform.forward * _currentSpeed * Time.fixedDeltaTime;

        Vector3 newPosition = _rb.position + forwardMove + lateralMove;
        newPosition.x = Mathf.Clamp(newPosition.x, -maxLateralPosition, maxLateralPosition);

        _rb.MovePosition(newPosition);
    }

    public void Setup(CarData carData)
    {
    forwardSpeed = carData.MaxSpeed;
    acceleration = carData.Acceleration;
    _currentSpeed = forwardSpeed;
    }
}
