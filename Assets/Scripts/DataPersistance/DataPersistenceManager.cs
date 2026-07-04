using System.Collections.Generic;
using UnityEngine;
using System.Linq;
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
    private IDataHandler dataHandler;
    public bool isDataLoaded = false;
    public FirebaseLoaderManager loaderManager;

    [SerializeField] private SaveMethod currentSaveMethod;

    public static DataPersistenceManager instance { get; private set; }

    public event Action OnDaysDataLoaded;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        dataPersistenceObjects = FindAllDataPersistenceObjects();

    }

    private async void Start()
    {
        dataHandler = DataHandlerFactory.CreateDataHandler(fileName, useEncryption);

        LoadGame();
    }

    public void NewGame()
    {
        this.gameData = new GameData();
    }

    public async void LoadGame()
    {
        loaderManager.ShowLoader();

        GameData data = await dataHandler.LoadUserDataAsync();

        if (data != null)
        {   
            this.gameData = data;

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
        if (gameData == null)
        {
            Debug.LogWarning("No data was found. A New Game needs to be started before data can be saved.");
            return;
        }

        foreach (IDataPersistence dataPersistenceObj in dataPersistenceObjects)
        {
            dataPersistenceObj.SaveData(gameData);
        }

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
            SaveGame();
        }
    }

    private List<IDataPersistence> FindAllDataPersistenceObjects()
    {
        IEnumerable<IDataPersistence> dataPersistenceObjects = FindObjectsOfType<MonoBehaviour>(true)
            .OfType<IDataPersistence>();

        return new List<IDataPersistence>(dataPersistenceObjects);
    }
}