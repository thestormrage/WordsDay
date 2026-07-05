using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PurchaseController : MonoBehaviour
{
    [Header("Ссылки на компоненты")]
    [SerializeField] private StepperController linkedStepper;
    [SerializeField] private Button purchaseButton;
    [SerializeField] private TextMeshProUGUI priceText;

    [Header("Настройки экономики")]
    [SerializeField] private int pricePerUnit = 5;
    [SerializeField] public bool isPack = false;
    [SerializeField] public int packMultiplier = 5;

    private void Start()
    {

        if (linkedStepper != null)
        {
            linkedStepper.OnValueChanged += RefreshPurchasePrice;
            RefreshPurchasePrice(linkedStepper.currentValue);
        }

        purchaseButton.onClick.AddListener(ProcessPurchase);
    }

    private void RefreshPurchasePrice(int currentQuantity)
    {
        int totalPrice = currentQuantity * pricePerUnit;

        priceText.text = totalPrice.ToString();

        //purchaseButton.interactable = currentQuantity > 0;
        purchaseButton.interactable = totalPrice <= DataPersistenceManager.instance.gameData.coins;
    }

    // Логика, выполняемая при нажатии на кнопку "Купить"
    private void ProcessPurchase()
    {
        int quantityToBuy = linkedStepper.currentValue;
        int finalPrice = quantityToBuy * pricePerUnit;
        priceText.text = finalPrice.ToString();

        if (isPack) {
            quantityToBuy *= packMultiplier;
        }

        // 3. Делегируем проведение транзакции Менеджеру Экономики
        bool isSuccess = EconomyManager.Instance.TryPurchaseHints(quantityToBuy, finalPrice);

        // 4. Отрабатываем UI / UX логику по результату
        if (isSuccess)
        {
            Debug.Log($"[UI Магазина] Успешно куплено {quantityToBuy} подсказок!");

            // TODO: Визуальный фидбек успеха:
            // - Воспроизвести звук покупки монет (AudioSource.PlayClipAtPoint)
            // - Запустить систему частиц (Particle System) с искрами
            // - Проиграть анимацию успеха на кнопке
        }
        else
        {
            Debug.LogWarning("[UI Магазина] Транзакция отклонена: недостаточно средств.");

            // TODO: Визуальный фидбек ошибки:
            // - Воспроизвести звук ошибки (глухой "бззз")
            // - Анимация покачивания (Shake) кнопки влево-вправо
            // - Открыть всплывающее окно "Не хватает монет! Перейти в банк?"
        }

        // Здесь будет ваш код списания валюты и добавления предметов в инвентарь/прогресс
    }

    private void OnDestroy()
    {
        if (linkedStepper != null)
        {
            linkedStepper.OnValueChanged -= RefreshPurchasePrice;
        }
        if (purchaseButton != null)
        {
            purchaseButton.onClick.RemoveListener(ProcessPurchase);
        }
    }
}