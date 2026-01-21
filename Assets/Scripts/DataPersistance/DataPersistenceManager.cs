using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;
using Firebase;
using Firebase.Extensions;
using Firebase.Database;
using System;

public enum SaveMethod
{
    File,
    Firebase
}

public class DataPersistenceManager : MonoBehaviour
{


    [Header("File Storage Config")]
    [SerializeField] private string fileName;
    [SerializeField] private bool useEncryption;

    public GameData gameData;
    private List<IDataPersistence> dataPersistenceObjects;
    //private FileDataHandler dataHandler;
    //private FirebaseDatahandler dataHandler;
    private IDataHandler dataHandler;
    public bool isDataLoaded = false;
    private const string storageMethod = "firebase";
    //private const string storageMethod = "file";
    public FirebaseLoaderManager loaderManager;

    [SerializeField] private SaveMethod currentSaveMethod;

    public static DataPersistenceManager instance { get; private set; }

    public event Action OnDaysDataLoaded;

    private void Awake()
    {
        //InitilizeManager.OnFirebaseInitialized += OnFirebaseReady;
        if (instance != null)
        {
            Debug.Log("Found more than one Data Persistence Manager in the scene. Destroying the newest one.");
            Destroy(gameObject);
            return;
        }
        instance = this;
        dataPersistenceObjects = FindAllDataPersistenceObjects();

    }

    private async void Start()
    {
        await InitilizeManager.FirebaseReady;

        Debug.Log("Firebase готов — можно загружать пользовательские данные");

        switch (currentSaveMethod)
        {
            case SaveMethod.File:
                dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, useEncryption);
                break;
            case SaveMethod.Firebase:
                dataHandler = new FirebaseDatahandler();
                break;
            default:
                break;
        }

        //switch (storageMethod)
        //{
        //    case "file":
        //        dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, useEncryption);
        //        break;
        //    case "firebase":
        //        dataHandler = new FirebaseDatahandler();
        //        break;
        //    default:
        //        break;
        //}

        //dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, useEncryption);
        //dataHandler = new FirebaseDatahandler();

        //dataPersistenceObjects = FindAllDataPersistenceObjects();
        LoadGame();
    }

    void OnDestroy()
    {
        // Отписываемся, чтобы избежать утечек памяти
        //InitilizeManager.OnFirebaseInitialized -= OnFirebaseReady;
        //Debug.Log("DataLoader отписан от OnFirebaseInitialized.");
    }

    //private void OnFirebaseReady()
    //{
    //    switch (storageMethod)
    //    {
    //        case "file":
    //            dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, useEncryption);
    //            break;
    //        case "firebase":
    //            dataHandler = new FirebaseDatahandler();
    //            break;
    //        default:
    //            break;
    //    }

    //    //dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, useEncryption);
    //    //dataHandler = new FirebaseDatahandler();

    //    dataPersistenceObjects = FindAllDataPersistenceObjects();
    //    LoadGame();
    //}

    public void NewGame()
    {
        this.gameData = new GameData();
    }

    //public void LoadGame()
    //{
    //    // load any saved data from a file using the data handler
    //    this.gameData = dataHandler.Load();
    //    // start a new game if the data is null and we're configured to initialize data for debugging purposes
    //    if (this.gameData == null)
    //    {
    //        NewGame();
    //    }

    //    // push the loaded data to all other scripts that need it
    //    foreach (IDataPersistence dataPersistenceObj in dataPersistenceObjects)
    //    {
    //        dataPersistenceObj.LoadData(gameData);
    //    }
    //}

    public async void LoadGame()
    {
        //dataHandler.LoadAsync(gameData =>
        //{
        //    if (gameData == null)
        //    {
        //        NewGame();
        //    }
        //    else
        //    {
        //        this.gameData = gameData;
        //        isDataLoaded = true;

        //        // push the loaded data to all other scripts that need it
        //        foreach (IDataPersistence dataPersistenceObj in dataPersistenceObjects)
        //        {
        //            dataPersistenceObj.LoadData(this.gameData);
        //        }
        //        EventManager.OnDataLoaded();
        //    }
        //});
        loaderManager.ShowLoader();

        //await InitilizeManager.FirebaseReady;

        GameData data = await dataHandler.LoadUserDataAsync();

        if (data != null)
        {
            Debug.Log($"User loaded! Coins: {data.coins}, Level: {data.currentLevel}");

            this.gameData = data;

            // push the loaded data to all other scripts that need it
            foreach (IDataPersistence dataPersistenceObj in dataPersistenceObjects)
            {
                dataPersistenceObj.LoadData(this.gameData);
            }
            isDataLoaded = true;
            EventManager.OnDataLoaded();
            OnDaysDataLoaded?.Invoke();
        }
        else
        {
            NewGame();
            Debug.LogWarning("User data is null. Started new game");
        }

        loaderManager.HideLoader();
    }

    async public void SaveGame()
    {
        Debug.Log(gameData.currentLevel + " сохранялка");
        // if we don't have any data to save, log a warning here
        if (gameData == null)
        {
            Debug.LogWarning("No data was found. A New Game needs to be started before data can be saved.");
            return;
        }

        // pass the data to other scripts so they can update it
        foreach (IDataPersistence dataPersistenceObj in dataPersistenceObjects)
        {
            dataPersistenceObj.SaveData(gameData);
        }

        //dataHandler.Save(gameData);
        await dataHandler.SaveAsync(gameData);


    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }



    private void OnApplicationPause()
    {
        if (gameData != null && dataHandler != null)
        {
            // Сохраняем данные только если они уже загружены
            Debug.Log("Game paused, saving data...");
            SaveGame();
        }
        else
        {
            Debug.Log("Game paused, but data not yet loaded. Skipping save.");
        }
    }


    private List<IDataPersistence> FindAllDataPersistenceObjects()
    {
        // FindObjectsofType takes in an optional boolean to include inactive gameobjects
        IEnumerable<IDataPersistence> dataPersistenceObjects = FindObjectsOfType<MonoBehaviour>(true)
            .OfType<IDataPersistence>();

        Debug.Log("Найдено объектов IDataPersistence: " + dataPersistenceObjects.Count());

        return new List<IDataPersistence>(dataPersistenceObjects);
    }


    
}