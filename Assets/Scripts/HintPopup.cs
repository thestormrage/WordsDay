using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HintPopup : MonoBehaviour
{
    public Button buyButton;
    public Button cancelButton;
    public Button showPopup;
    public Button watchAddButton;
    public TMP_Text coinText;
    public GameObject quantity;

    private int hintPrice = 10; // Цена подсказки

    void Start()
    {
        // Скрываем попап при старте
        gameObject.SetActive(false);

        // Назначаем обработчики кнопок
        // Вешаем модалку покупки подсказок если только их 0
        //if (DataPersistenceManager.instance.gameData.hintCount == 0)
        //{
        //    showPopup.onClick.AddListener(ShowPopup);
        //}
        //showPopup.onClick.AddListener(ShowPopup);
        //buyButton.onClick.AddListener(ShowPopup);
        cancelButton.onClick.AddListener(ClosePopup);
        buyButton.onClick.AddListener(BuyHint);
        watchAddButton.onClick.AddListener(WatchAdd);

        if (RewardedAdsManager.instance != null)
            RewardedAdsManager.instance.LoadAd();
    }

    // Показываем попап
    public void ShowPopup()
    {
        if (DataPersistenceManager.instance.gameData.hintCount <= 0)
        {
            gameObject.SetActive(true);
        }
        //coinText.text = "Цена: " + hintPrice + " монет";
    }

    // Покупка подсказки
    void BuyHint()
    {
        if(DataPersistenceManager.instance.gameData.coins >= hintPrice)
        {
            DataPersistenceManager.instance.gameData.coins -= hintPrice;
            DataPersistenceManager.instance.gameData.hintCount++;
            EventManager.OnCoinCollected();
            quantity.GetComponent<TMP_Text>().text = DataPersistenceManager.instance.gameData.hintCount.ToString();
            ClosePopup();
            Debug.Log("Покупка подсказки прошла");
        } else
        {
            Debug.Log("Недостаточно монет!");
        }
        
 
    }

    // Закрываем попап
    void ClosePopup()
    {
        gameObject.SetActive(false);
        showPopup.interactable = true;
    }

    void WatchAdd()
    {
        if (RewardedAdsManager.instance == null)
        {
            Debug.LogError("RewardedAdsManager not found in scene!");
            return;
        }

        RewardedAdsManager.instance.ShowAd(OnRewardEarned);
    }

    void OnRewardEarned()
    {
        Debug.Log("Player earned reward! Adding 1 hint...");
        // добавь +1 подсказку игроку
        DataPersistenceManager.instance.gameData.hintCount++;
        quantity.GetComponent<TMP_Text>().text = DataPersistenceManager.instance.gameData.hintCount.ToString();
        // закрой модалку или обнови UI
        ClosePopup();
    }

    public void UpdateHintQuantity()
    {
        quantity.GetComponent<TMP_Text>().text = DataPersistenceManager.instance.gameData.hintCount.ToString();
    }
}
