using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    public static EconomyManager Instance { get; private set; }

    [Header("Цены подсказок")]
    public int hintPriceOnLevel = 5;
    public int hintPriceStoreOne = 5;
    public int hintPackPriceStore = 20;

    [Header("Награды за миссии")]
    public int rewardMissionWords = 10;
    public int rewardMissionHintsCoins = 10;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Проверка, хватает ли денег
    public bool CanAfford(int price)
    {
        return DataPersistenceManager.instance.gameData.coins >= price;
    }

    // Транзакция покупки подсказок
    public bool TryPurchaseHints(int hintsQuantity, int totalPrice)
    {
        if (!CanAfford(totalPrice))
            return false;

        var gameData = DataPersistenceManager.instance.gameData;

        // Списываем и начисляем
        gameData.coins -= totalPrice;
        gameData.hintCount += hintsQuantity;

        // Вызываем глобальные события через вашу Шину Событий
        EventManager.OnCoinsChanged(gameData.coins);
        EventManager.OnHintsChanged(gameData.hintCount);
        EventManager.OnCoinCollected();

        // Сохраняем состояние
        DataPersistenceManager.instance.SaveGame();

        return true;
    }

    // Опционально: Метод для начисления монет (например, за пройденный уровень или дейлик)
    public void AddCoins(int amount)
    {
        var gameData = DataPersistenceManager.instance.gameData;
        gameData.coins += amount;

        EventManager.OnCoinsChanged(gameData.coins);
        DataPersistenceManager.instance.SaveGame();
    }
}