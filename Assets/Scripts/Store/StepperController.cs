using TMPro; // Обязательно подключаем пространство имен TextMeshPro
using UnityEngine;
using UnityEngine.UI;
using System;

public class StepperController : MonoBehaviour
{
    [Header("UI Компоненты")]
    [SerializeField] private Button minusButton;
    [SerializeField] private Button plusButton;
    [SerializeField] public TextMeshProUGUI valueText; // Или Text, если используете старый UI

    [Header("Настройки")]
    [SerializeField] public int currentValue = 10;
    [SerializeField] private int minValue = 0;
    [SerializeField] private int maxValue = 99;
    [SerializeField] private int step = 1;
    [SerializeField] private int pricePerUnit = 25;

    public event Action<int> OnValueChanged;

    private int initialValue;

    private void Awake()
    {
        // Запоминаем стартовое значение один раз при запуске игры
        initialValue = currentValue;
    }

    private void OnEnable()
    {
        // Каждый раз, когда объект активируется (модалка открывается),
        // сбрасываем счетчик на начальное значение
        currentValue = initialValue;

        // Обновляем визуальное состояние кнопок и текста
        UpdateUI();
    }

    private void Start()
    {
        // Подписываем методы на события клика кнопок через код.
        // Это надежнее, чем назначать их вручную в Инспекторе.
        minusButton.onClick.AddListener(DecreaseValue);
        plusButton.onClick.AddListener(IncreaseValue);

        // Обновляем текст при старте
        UpdateUI();
    }

    private void IncreaseValue()
    {
        if (currentValue < maxValue)
        {
            currentValue += step;
            UpdateUI();
        }
    }

    private void DecreaseValue()
    {
        if (currentValue > minValue)
        {
            currentValue -= step;
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        // Обновляем текстовое поле
        valueText.text = currentValue.ToString();

        // Отключаем кнопки, если достигнут лимит (опционально, но улучшает UX)
        minusButton.interactable = currentValue > minValue;

        bool canAffordNext = true;

        int currentCoins = DataPersistenceManager.instance.gameData.coins;
        int costOfNextStep = (currentValue + step) * pricePerUnit;
        canAffordNext = currentCoins >= costOfNextStep;

        plusButton.interactable = currentValue < maxValue && canAffordNext;

        OnValueChanged?.Invoke(currentValue);
    }

    private void OnDestroy()
    {
        // Отписываемся от событий при уничтожении объекта, чтобы избежать утечек памяти
        if (minusButton != null) minusButton.onClick.RemoveListener(DecreaseValue);
        if (plusButton != null) plusButton.onClick.RemoveListener(IncreaseValue);
    }
}