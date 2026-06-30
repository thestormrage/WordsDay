using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LetterSetter : MonoBehaviour
{
    public GameObject letterPrefab;
    public GameObject craftedWord;
    public GameObject LevelContainer;
    public GameObject MenuItemPrefab;
    public TMP_Text mainMenuCoinText;
    public TMP_Text levelMenuCoinText;
    public GameObject openNextLetterHintButton;
    [SerializeField] AudioSource _slotButtonSound;
    [SerializeField] AudioSource _successWordSound;

    void Start()
    {

        craftedWord = GameObject.Find("CraftedWord");
        _slotButtonSound = GameObject.Find("SlotButtonSound").GetComponent<AudioSource>();
        _successWordSound = GameObject.Find("SuccessWordSound").GetComponent<AudioSource>();
        //craftedWord.transform.GetChild(1).GetComponent<TMP_Text>().text = "";
        // Для чего загрузка слова с подсказки? Чтобы при активированной подсказке и незаконченном уровне можно было видеть открытые буквы
        //if (DataPersistenceManager.instance.gameData.hintIndex > 0)
        //{
        //    var letters = craftedWord.transform.GetChild(1).GetComponent<TMP_Text>().text;

        //    letters = MenuGenerator.currentWord.Substring(0, DataPersistenceManager.instance.gameData.hintIndex);

        //    foreach (char let in letters)
        //    {
        //        openNextLetterHintButton.GetComponent<Hints>().UpdateKeyboard(let);
        //    }
        //}

        string letter = letterPrefab.transform.GetChild(0).GetComponent<TMP_Text>().text.ToString();

        letterPrefab.GetComponent<Button>().onClick.AddListener(() => OnButtonClick(letter));
    }

    private void OnButtonClick(string text)
    {
        craftedWord.transform.GetChild(1).GetComponent<TMP_Text>().text += text;
        letterPrefab.GetComponent<Button>().interactable = false;

        //if (craftedWord.transform.GetChild(1).GetComponent<TMP_Text>().text == MenuGenerator.currentWord)
        //{
        //    Color green = new Color(0.5773749f, 0.9056604f, 0.4314703f, 0.8078431f);
        //    craftedWord.transform.GetChild(0).GetComponent<Image>().color = green;
        //    Level.isLevelDone = true;
        //    DataPersistenceManager.instance.gameData.isLevelDone = true;
        //    DataPersistenceManager.instance.gameData.currentWord = "";
        //    DataPersistenceManager.instance.gameData.currentLevel++;
        //    DataPersistenceManager.instance.gameData.coins++;
        //    // Сбрасываем открытое подсказками слово так как прошли уровень
        //    GameObject hintsButton = GameObject.FindGameObjectWithTag("HintButton");
        //    hintsButton.GetComponent<Hints>().hintIndex = 0;
        //    DataPersistenceManager.instance.gameData.hintIndex = 0;

        //    EventManager.OnCoinCollected();

        //    ActivateMenuItem();
        //    CreateMenuItem();
        //}
        CompleteLevel();
        _slotButtonSound.Play();
    }

    public void ActivateMenuItem()
    {
        Destroy(LevelContainer.transform.GetChild(0).gameObject);
        LevelContainer.transform.GetChild(1).GetComponent<Button>().interactable = true;
    }

    public void CreateMenuItem()
    {
        int level = DataPersistenceManager.instance.gameData.currentLevel + (LevelContainer.transform.childCount - 1);
        
        GameObject menuItem = Instantiate(MenuItemPrefab);
        menuItem.transform.SetParent(LevelContainer.transform, false);
        
        string text = menuItem.transform.GetChild(0).GetComponent<TMP_Text>().text = "Уровень " + level.ToString();
        menuItem.GetComponent<Button>().interactable = false;

        menuItem.GetComponent<Button>().onClick.AddListener(() => OnButtonClick(level));


    }

    public void OnButtonClick(int level)
    {
        MenuGenerator menuGenerator = LevelContainer.GetComponent<MenuGenerator>();
        menuGenerator.hideMenu();
        menuGenerator.startLevel(DataPersistenceManager.instance.gameData.currentLevel);
    }

    public void CompleteLevel()
    {
        if (craftedWord.transform.GetChild(1).GetComponent<TMP_Text>().text == MenuGenerator.currentWord && !Level.isLevelDone)
        {
            Color green = new Color(0.5773749f, 0.9056604f, 0.4314703f, 0.8078431f);
            craftedWord.transform.GetChild(0).GetComponent<Image>().color = green;
            Level.isLevelDone = true;
            DataPersistenceManager.instance.gameData.isLevelDone = true;
            DataPersistenceManager.instance.gameData.currentWord = "";
            DataPersistenceManager.instance.gameData.currentLevel++;
            DataPersistenceManager.instance.gameData.coins++;
            // Сбрасываем открытое подсказками слово так как прошли уровень
            GameObject hintsButton = GameObject.FindGameObjectWithTag("HintButton");
            hintsButton.GetComponent<Hints>().hintIndex = 0;
            DataPersistenceManager.instance.gameData.hintIndex = 0;

            // деактивировать кнопку подсказок
         
            hintsButton.GetComponent<Button>().interactable = false;

            EventManager.OnCoinCollected();
            DailyMissionsManager.Instance.OnWordGuessed();

            ActivateMenuItem();
            CreateMenuItem();
            _successWordSound.Play();
        }
    }
}
