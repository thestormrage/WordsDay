using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LevelTextUI : MonoBehaviour
{
    [SerializeField] private TMP_Text levelText;
    [SerializeField] int currentLevel;

    private void Start()
    {
        EventManager.DataLoaded += UpdateLevelText;
        EventManager.CoinCollected += UpdateLevelText;
        UpdateLevelText();
    }

    public void UpdateLevelText()
    {
        int level = DataPersistenceManager.instance.gameData.currentLevel;
        levelText.text = $"Уровень {level}";
    }

    private void OnDestroy()
    {
        EventManager.DataLoaded -= UpdateLevelText;
        EventManager.CoinCollected -= UpdateLevelText;
    }
}
