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
    private int hintPrice = 10;

    void Start()
    {
        gameObject.SetActive(false);

        cancelButton.onClick.AddListener(ClosePopup);
        buyButton.onClick.AddListener(BuyHint);
        watchAddButton.onClick.AddListener(WatchAdd);
    }

    public void ShowPopup()
    {
        if (DataPersistenceManager.instance.gameData.hintCount <= 0)
        {
            gameObject.SetActive(true);
        }
    }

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
        if (GameServices.Instance.Ads == null)
        {
            Debug.LogError("RewardedAdsManager not found in scene!");
            return;
        }

        GameServices.Instance.Ads.ShowRewarded(OnRewardEarned);
    }

    void OnRewardEarned()
    {
        Debug.Log("Player earned reward! Adding 1 hint...");
        DataPersistenceManager.instance.gameData.hintCount++;
        quantity.GetComponent<TMP_Text>().text = DataPersistenceManager.instance.gameData.hintCount.ToString();
        ClosePopup();
    }

    public void UpdateHintQuantity()
    {
        quantity.GetComponent<TMP_Text>().text = DataPersistenceManager.instance.gameData.hintCount.ToString();
    }
}
