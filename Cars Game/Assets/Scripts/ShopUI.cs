using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ShopUI : MonoBehaviour
{
    [SerializeField] private ShopManager shopManager;
    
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

    [Header("Гараж и Камера")]
    [SerializeField] private GarageSpawner garageSpawner;
    [SerializeField] private MenuCameraController cameraController;

    private Coroutine _warningCoroutine;

        private void Awake()
    {
        shopManager.OnCarSelectedForView += UpdateView;
        shopManager.OnCoinsChanged += UpdateCoinsText;
        shopManager.OnNotEnoughCoins += ShowWarning;
    }

    private void Start()
    {
        buyButton.onClick.AddListener(shopManager.BuyCurrentCar);
        playButton.onClick.AddListener(shopManager.PlayCurrentCar);
        nextButton.onClick.AddListener(shopManager.NextCar);
        prevButton.onClick.AddListener(shopManager.PreviousCar);

        playButton.onClick.AddListener(() => UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene"));

        if (garageSpawner != null && cameraController != null)
        {
            cameraController.Setup(garageSpawner.SpawnedCars);
            shopManager.OnCarIndexChanged += cameraController.SetTarget;
        }

        shopManager.ForceUpdateUI();  

        if (notEnoughCoinsPanel != null) 
            notEnoughCoinsPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (shopManager != null)
        {
            shopManager.OnCarSelectedForView -= UpdateView;
            shopManager.OnCoinsChanged -= UpdateCoinsText;
            shopManager.OnNotEnoughCoins -= ShowWarning;

            if (cameraController != null)
                shopManager.OnCarIndexChanged -= cameraController.SetTarget;
        }
    }

    private void ShowWarning()
    {
        if (notEnoughCoinsPanel == null) return;

        if (_warningCoroutine != null)
            StopCoroutine(_warningCoroutine);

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