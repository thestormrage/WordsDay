using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Linq;
using Random = UnityEngine.Random;
using System.IO;
//using Firebase;
//using Firebase.Extensions;

public class MenuGenerator : MonoBehaviour, IDataPersistence
{
    public GameObject MenuItemPrefab;
    public GameObject SlotItemPrefab;
    public int itemsCount;
    private string word;
    private int letterCount;
    public GameObject mainLevel;
    //private List<string> wordList = new List<string> { "unity", "game", "development", "script", "anagram" };
    public static string currentWord;

    public GameObject resetButton;
    public GameObject nextButton;
    public GameObject hintButton;
    public GameObject craftedWord;
    public GameObject levelName;
    public HintWordRevealer hintRevealer;
    public GameObject inputField;

    private string[] wordList;

    [SerializeField] AudioSource _menuButtonSound;

    private void Awake()
    {
        Debug.Log("MenuGenerator instance: " + gameObject.GetInstanceID());
    }

    void Start()
    {
        //FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        //{
        //    FirebaseApp app = FirebaseApp.DefaultInstance;
        //    Debug.Log("Firebase инициализирован.");
        //});


        string path = Path.Combine(Application.streamingAssetsPath,"summary.txt");
        var textFile = Resources.Load<TextAsset>("summary");
        var content = textFile.text;
        wordList = content.Split("\n");
        //wordList = new List<string>(AllWords);
        //Debug.Log(textFile);
        // Проверка наличия файла
        //if (File.Exists(path))
        //{
        //    // Чтение всех строк из файла
        //    wordList = File.ReadAllLines(path);
        //    Debug.Log(wordList);
        //    //wordList = Resources.Load<TextAsset>(path);

        //    // Теперь у вас есть массив слов wordList, который вы можете использовать в вашей игре
        //}
        //else
        //{
        //    Debug.LogError("Файл базы данных не найден!");
        //}

        //DataPersistenceManager.instance.LoadGame();
       
        for (int i = DataPersistenceManager.instance.gameData.currentLevel; i < DataPersistenceManager.instance.gameData.currentLevel + 10; i++)
        {
            int level = i;

            GameObject menuItem = Instantiate(MenuItemPrefab);
            menuItem.transform.SetParent(this.gameObject.transform, false);
            string text = menuItem.transform.GetChild(0).GetComponent<TMP_Text>().text = "Уровень " + i.ToString();
            
            if (level != DataPersistenceManager.instance.gameData.currentLevel)
            {
                menuItem.GetComponent<Button>().interactable = false;
            }

            menuItem.GetComponent<Button>().onClick.AddListener(() => OnButtonClick(level));

        }
    }

    public void OnButtonClick(int level)
    {
        // Hide/show levels and menus here
        hideMenu();
        startLevel(DataPersistenceManager.instance.gameData.currentLevel);
        _menuButtonSound.Play();
    }

    public void hideMenu()
    {
        GameObject.Find("Levels").SetActive(false);
    }

    public void startLevel(int level)
    {
        mainLevel.SetActive(true);
        //word = getWord();
        if (!DataPersistenceManager.instance.gameData.isLevelDone)
        {
            word = DataPersistenceManager.instance.gameData.currentWord;
        } else
        {
            word = GetRandomWordByLength(GetWordLenghtByLevel(DataPersistenceManager.instance.gameData.currentLevel));
            DataPersistenceManager.instance.gameData.isLevelDone = false;
        }

        Debug.Log(word);
        currentWord = word;
        // Как сохранять текущее слово
        DataPersistenceManager.instance.gameData.currentWord = currentWord;
        letterCount = word.Length;
        setLevelName(level);
        loadSlots();
        loadKeyboard();

        if (hintRevealer != null)
        {
            hintRevealer.showWord();
        }
    }

    private void setLevelName(int level)
    {
        levelName.GetComponent<TMP_Text>().text = "Уровень " + DataPersistenceManager.instance.gameData.currentLevel;
    }

    //private string getWord()
    //{
    //    int randomIndex = Random.Range(0, wordList.Count);
    //    return wordList[randomIndex];
    //}

    private void loadKeyboard()
    {

        resetButton.GetComponent<Button>().interactable = true;
        nextButton.GetComponent<Button>().interactable = false;
        hintButton.GetComponent<Button>().interactable = true;
        Color white = new Color(1f, 1f, 1f, 0.3803922f);
        craftedWord.transform.GetChild(0).GetComponent<Image>().color = white;
        Level.isLevelDone = false;
        craftedWord.transform.GetChild(1).GetComponent<TMP_Text>().text = "";
    }

    private void loadSlots()
    {
        //GameObject inputField = GameObject.Find("InputField");
        //foreach (Transform child in inputField.transform)
        //{
        //    //Destroy(child.gameObject);
        //    DestroyImmediate(child.gameObject);
        //}

        // Для моментального удаления слотов
        for (int i = inputField.transform.childCount - 1; i >= 0; i--)
        DestroyImmediate(inputField.transform.GetChild(i).gameObject);
       
        foreach (char c in ScrambleWord(currentWord))
        {
            GameObject slotItem = Instantiate(SlotItemPrefab);
            slotItem.transform.SetParent(inputField.transform, false);
            string text = slotItem.transform.GetChild(0).GetComponent<TMP_Text>().text = c.ToString();
            slotItem.AddComponent<LetterSetter>();
            slotItem.GetComponent<LetterSetter>().LevelContainer = gameObject;
            slotItem.GetComponent<LetterSetter>().letterPrefab = slotItem;
            slotItem.GetComponent<LetterSetter>().MenuItemPrefab = MenuItemPrefab;
        }
    }

    public string ScrambleWord(string word)
    {
        return new string(word.ToCharArray().OrderBy(x => Guid.NewGuid()).ToArray());
    }

    public void LoadData(GameData data)
    {
        DataPersistenceManager.instance.gameData.currentLevel = data.currentLevel;
    }

    public void SaveData(GameData data)
    {
        data.currentLevel = DataPersistenceManager.instance.gameData.currentLevel;
    }

    // Метод для получения случайного слова заданной длины
    public string GetRandomWordByLength(int length)
    {
        if(wordList != null)
        {
            string[] filteredWords = wordList.Where(word => word.Length == length).ToArray();
            // Проверка наличия слов указанной длины
            if (filteredWords.Length > 0)
            {
                // Получение случайного слова из отфильтрованного списка
                string randomWord = filteredWords[Random.Range(0, filteredWords.Length)];

                return randomWord;
            }
            else
            {
                Debug.LogWarning($"Слова длины {length} не найдены в базе данных.");
                return null;
            }
        } else
        {
            Debug.LogWarning("Список слов пуст или не инициализирован!");
            return null;
        }
        // Фильтрация слов по длине
        

        
    }

    public int GetWordLenghtByLevel(int level)
    {
        int baseWordLength = 3;
        int increaseInterval = 11;
        int wordLength = baseWordLength + (level / increaseInterval);

        if(wordLength > 12)
        {
            wordLength = 12;
        }

        return wordLength;
    }
}
