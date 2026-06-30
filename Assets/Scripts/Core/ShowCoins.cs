using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Events;

public class ShowCoins : MonoBehaviour
{
    public TMP_Text coinText;

    private void Start()
    {
        coinText = GetComponent<TMP_Text>();
        
        EventManager.CoinCollected += UpdateCoinText;
        EventManager.DataLoaded += UpdateCoinText;

        UpdateCoinText();
    }

    private void OnDestroy()
    {
        EventManager.CoinCollected -= UpdateCoinText;
        EventManager.DataLoaded -= UpdateCoinText;
    }

    void UpdateCoinText()
    {
        coinText.text = DataPersistenceManager.instance.gameData.coins.ToString();
    }
}
