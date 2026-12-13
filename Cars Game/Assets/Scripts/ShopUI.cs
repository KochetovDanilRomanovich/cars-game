using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using VContainer;

public class ShopUI : MonoBehaviour
{
    [Header("UI Элементы")]
    [SerializeField] private TextMeshProUGUI carNameText;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private TextMeshProUGUI coinsText;
    
    [Header("Кнопки")]
    [SerializeField] private Button buyButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button prevButton;
    [SerializeField] private Button playButton;

    [Header("Ошибки")]
    [SerializeField] private GameObject notEnoughCoinsPanel;

    private ShopManager _shopManager;
    private GarageSpawner _garageSpawner;
    private MenuCameraController _cameraController;
    private Coroutine _warningCoroutine;

    [Inject]
    public void Construct(ShopManager shopManager, GarageSpawner garageSpawner, MenuCameraController cameraController)
    {
        _shopManager = shopManager;
        _garageSpawner = garageSpawner;
        _cameraController = cameraController;
    }

    private void Awake()
    {
        _shopManager.OnCarSelectedForView += UpdateView;
        _shopManager.OnCoinsChanged += UpdateCoinsText;
        _shopManager.OnNotEnoughCoins += ShowWarning;
    }

    private void Start()
    {
        buyButton.onClick.AddListener(_shopManager.BuyCurrentCar);
        playButton.onClick.AddListener(_shopManager.PlayCurrentCar);
        nextButton.onClick.AddListener(_shopManager.NextCar);
        prevButton.onClick.AddListener(_shopManager.PreviousCar);

        if (_garageSpawner != null && _cameraController != null)
        {
            _cameraController.Setup(_garageSpawner.SpawnedCars);
            _shopManager.OnCarIndexChanged += _cameraController.SetTarget;
        }

        _shopManager.ForceUpdateUI();  

        if (notEnoughCoinsPanel != null) 
            notEnoughCoinsPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (_shopManager != null)
        {
            _shopManager.OnCarSelectedForView -= UpdateView;
            _shopManager.OnCoinsChanged -= UpdateCoinsText;
            _shopManager.OnNotEnoughCoins -= ShowWarning;

            if (_cameraController != null)
                _shopManager.OnCarIndexChanged -= _cameraController.SetTarget;
        }
    }

    private void ShowWarning()
    {
        if (notEnoughCoinsPanel == null) return;
        if (_warningCoroutine != null) StopCoroutine(_warningCoroutine);
        _warningCoroutine = StartCoroutine(WarningRoutine());
    }

    private IEnumerator WarningRoutine()
    {
        notEnoughCoinsPanel.SetActive(true);
        yield return new WaitForSecondsRealtime(2f);
        notEnoughCoinsPanel.SetActive(false);
        _warningCoroutine = null;
    }

    private void UpdateView(CarData car, bool isUnlocked)
    {
        carNameText.text = car.DisplayName;
        priceText.text = isUnlocked ? "Куплено" : $"Цена: {car.Price}";

        buyButton.gameObject.SetActive(!isUnlocked);
        playButton.gameObject.SetActive(isUnlocked);
    }

    private void UpdateCoinsText(int coins)
    {
        coinsText.text = $"Монеты: {coins}";
    }
}