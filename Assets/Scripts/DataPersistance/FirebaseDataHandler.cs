using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase;
using Firebase.Database;
using Firebase.Extensions;
using System;
using System.Threading.Tasks;

public class FirebaseDatahandler : IDataHandler
{
    DatabaseReference app = null;

    //void Start()
    //{
    //    // Get the root reference location of the database.
    //    DatabaseReference app = FirebaseDatabase.DefaultInstance.RootReference;
    //}

    public FirebaseDatahandler()
    {
        FirebaseDatabase.DefaultInstance.SetPersistenceEnabled(false);
        app = FirebaseDatabase.DefaultInstance.RootReference;
    }

    //void Awake()
    //{
    //    // Подписываемся на событие инициализации Firebase
    //    InitilizeManager.OnFirebaseInitialized += OnFirebaseReady;
    //    Debug.Log("DataLoader подписан на OnFirebaseInitialized.");
    //}

    //void OnDestroy()
    //{
    //    // Отписываемся, чтобы избежать утечек памяти
    //    InitilizeManager.OnFirebaseInitialized -= OnFirebaseReady;
    //    Debug.Log("DataLoader отписан от OnFirebaseInitialized.");
    //}

    //private void OnFirebaseReady()
    //{
    //    Debug.Log("Firebase готов! DataLoader начинает загрузку данных.");

    //    // Теперь Firebase гарантированно инициализирован, можно безопасно
    //    // получать ссылки на базы данных и выполнять запросы.
    //    app = FirebaseDatabase.DefaultInstance.RootReference;
    //    // docReference = FirebaseFirestore.DefaultInstance.Collection("users").Document("someUserId");

    //    LoadUserData(); // Начинаем загрузку данных
    //}

    //private async void LoadUserData()
    //{
    //    if (app == null)
    //    {
    //        Debug.LogError("dbReference не инициализирован. Firebase, возможно, не готов.");
    //        return;
    //    }

    //    try
    //    {
    //        GameData loadedData = new GameData();
    //        //DataSnapshot snapshot = await app.Child("users").Child("testUser").GetValueAsync();
    //        DataSnapshot snapshot = await app.Child("players").Child(PlayerPrefs.GetString("UserUID")).GetValueAsync();

    //        if (snapshot.Exists)
    //        {
    //            string json = snapshot.GetRawJsonValue();
    //            Debug.Log($"Получены данные пользователя: {json}");
    //            // Десериализация данных в вашу модель
    //        }
    //        else
    //        {
    //            Debug.Log("Данные пользователя не найдены.");
    //        }
    //    }
    //    catch (System.Exception e)
    //    {
    //        Debug.LogError($"Ошибка при загрузке данных пользователя: {e.Message}");
    //    }
    //}


    public GameData Load()
    {
        GameData loadedData = null;

        // Убеждаемся, что ссылка на базу данных инициализирована
        if (app != null)
        {
            var users = app.Child("players").Child(PlayerPrefs.GetString("UserUID")).GetValueAsync().ContinueWithOnMainThread(task => {
                if (task.IsCompleted)
                {
                    string json = task.Result.GetRawJsonValue();
                    DataSnapshot snapshot = task.Result;
                    Debug.Log("Data loaded: " + snapshot.Value);
                    loadedData = JsonUtility.FromJson<GameData>(json);

                    
                    GameData playerData = JsonUtility.FromJson<GameData>(json);
                    Debug.Log($"Player data loaded: {playerData.coins}, Score: {playerData.coins}, Level: {playerData.currentLevel}");
                }
                else
                {
                    Debug.LogError("Failed to load data.");
                }
            });
        }
        else
        {
            Debug.LogError("Database reference not initialized.");
        }

        return loadedData;
    }

    public void Save(GameData data)
    {
        string json = JsonUtility.ToJson(data);

        // Сохраняем данные игрока в Firebase по UID
        app.Child("players").Child(PlayerPrefs.GetString("UserUID")).SetRawJsonValueAsync(json).ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted)
            {
                Debug.Log("Player data saved successfully.");
            }
            else
            {
                Debug.LogError($"Failed to save player data: {task.Exception}");
            }
        });

    }

    public void LoadAsync(Action<GameData> onComplete)
    {
        //GameData loadedData = null;
        GameData loadedData = new GameData();

        // Убеждаемся, что ссылка на базу данных инициализирована
        if (app != null)
        {
            
            app.Child("players").Child(PlayerPrefs.GetString("UserUID")).GetValueAsync().ContinueWithOnMainThread(task =>
            {
                if (task.IsCompleted && task.Result.Exists)
                {
                    string uid = PlayerPrefs.GetString("UserUID");
                    //Debug.Log("UID in LoadAsync: " + uid);
                    var localTask = task;
                    Debug.Log($"LoadAsync: userId={uid}, FirebaseApp={FirebaseApp.DefaultInstance}, Database={FirebaseDatabase.DefaultInstance}");
                    if (task.IsCompletedSuccessfully)
                    {
                        Debug.Log("Firebase raw snapshot: " + task.Result.GetRawJsonValue());
                    }

                    string json = task.Result.GetRawJsonValue();
                    DataSnapshot snapshot = task.Result;
                    //Debug.Log("Data loaded: " + snapshot.Value);
                    loadedData = JsonUtility.FromJson<GameData>(json);


                    GameData playerData = JsonUtility.FromJson<GameData>(json);
                    //Debug.Log($"Player data loaded: {playerData.coins}, Score: {playerData.coins}, Level: {playerData.currentLevel}");

                    EventManager.OnDataLoaded();

                    // Передаем данные через коллбэк
                    onComplete?.Invoke(loadedData);
                }
                else
                {
                    Debug.LogError("Failed to load data or data does not exist.");
                    onComplete?.Invoke(null);
                }
            });
        }
        else
        {
            Debug.LogError("Database reference not initialized.");
            onComplete?.Invoke(null);
        }
    }

    public async Task<GameData> LoadUserDataAsync()
    {
     

        string userUid = PlayerPrefs.GetString("UserUID");

        if (string.IsNullOrEmpty(userUid))
        {
            Debug.LogError("UserUID is not set in PlayerPrefs.");
            return null;
        }

        if (app == null)
        {
            Debug.LogError("Database reference not initialized.");
            return null;
        }

        try
        {
            var snapshot = await app.Child("players").Child(userUid).GetValueAsync();

            if (snapshot.Exists)
            {
                string json = snapshot.GetRawJsonValue();
                Debug.Log("Firebase raw snapshot: " + json);

                GameData data = JsonUtility.FromJson<GameData>(json);

                EventManager.OnDataLoaded(); // если всё ещё нужно событие

                int coins = int.Parse(snapshot.Child("coins").Value.ToString());
                int level = int.Parse(snapshot.Child("currentLevel").Value.ToString());
                Debug.Log($"Coins: {coins}, Level: {level}");

                return data;
            }
            else
            {
                Debug.LogWarning("No data exists for this user.");
                return null;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to load data from Firebase: {ex.Message}");
            return null;
        }
    }

    public async Task SaveAsync(GameData data)
    {
        string json = JsonUtility.ToJson(data);
        string userUid = PlayerPrefs.GetString("UserUID");

        if (string.IsNullOrEmpty(userUid))
        {
            Debug.LogError("UserUID is not set in PlayerPrefs.");
            return;
        }

        try
        {
            await app.Child("players").Child(userUid).SetRawJsonValueAsync(json);
            Debug.Log("Player data saved successfully.");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to save player data: {ex.Message}");
        }
    }

}
