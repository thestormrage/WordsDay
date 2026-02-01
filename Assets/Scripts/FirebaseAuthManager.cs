using Firebase.Auth;
using Firebase.Extensions;
using System;
using System.Collections;
using UnityEngine;
using System.Threading.Tasks;

public class FirebaseAuthManager : MonoBehaviour
{
    private FirebaseAuth auth;
    public string userId;

    private void Awake()
    {
        //InitilizeManager.OnFirebaseInitialized += OnFirebaseReady;
    }

    void OnDestroy()
    {
        // Отписываемся, чтобы избежать утечек памяти
        //InitilizeManager.OnFirebaseInitialized -= OnFirebaseReady;
        //Debug.Log("FirebaseAuthManager отписан от OnFirebaseInitialized.");
    }

    private async void Start()
    {
        //PlayerPrefs.DeleteAll();

        await InitilizeManager.FirebaseReady;

        auth = FirebaseAuth.DefaultInstance;
        //PlayerPrefs.DeleteAll();

        if (auth == null)
        {
            Debug.LogError("FirebaseAuth.DefaultInstance is null!");
        }
        else
        {
            Debug.Log("FirebaseAuth assigned successfully.");
        }

        Debug.Log("PlayerPrefs содержимое:");

        foreach (string key in GetAllKeys())
        {
            string value = PlayerPrefs.GetString(key, "Не найдено");
            Debug.Log($"Ключ: {key}, Значение: {value}");
        }

        // Проверяем, сохранен ли UID
        if (PlayerPrefs.HasKey("UserUID"))
        {
            // Загружаем UID из PlayerPrefs
            userId = PlayerPrefs.GetString("UserUID");
            Debug.Log($"User UID loaded: {userId}");
        }
        else
        {
            // Выполняем анонимную авторизацию, если UID отсутствует
            //SignInAnonymously();
            await SignInAnonymouslyAsync();
        }
    }

    private void OnFirebaseReady()
    {
       
        auth = FirebaseAuth.DefaultInstance;
        //PlayerPrefs.DeleteAll();

        Debug.Log("PlayerPrefs содержимое:");

        foreach (string key in GetAllKeys())
        {
            string value = PlayerPrefs.GetString(key, "Не найдено");
            Debug.Log($"Ключ: {key}, Значение: {value}");
        }

        // Проверяем, сохранен ли UID
        if (PlayerPrefs.HasKey("UserUID"))
        {
            // Загружаем UID из PlayerPrefs
            userId = PlayerPrefs.GetString("UserUID");
            Debug.Log($"User UID loaded: {userId}");
        }
        else
        {
            // Выполняем анонимную авторизацию, если UID отсутствует
            SignInAnonymously();
        }
    }

    private void SignInAnonymously()
    {
        auth.SignInAnonymouslyAsync().ContinueWithOnMainThread(task => {
            if (task.IsCanceled)
            {
                Debug.LogError("SignInAnonymouslyAsync was canceled.");
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("SignInAnonymouslyAsync encountered an error: " + task.Exception);
                return;
            }

            Firebase.Auth.AuthResult result = task.Result; //Новая версия Firebase
            //Firebase.Auth.FirebaseUser result = task.Result; // Старая версия Firebase

            if (result != null && result.User != null) //Новая версия Firebase
            //if (result != null && result.UserId != null) // Старая версия Firebase
            {
                userId = result.User.UserId; //Новая версия Firebase
                //userId = result.UserId; // Старая версия Firebase

                // Передаем в корутину для выполнения в главном потоке
                StartCoroutine(SaveUserUID(userId));
            }
            else
            {
                Debug.LogError("Result or User is null.");
            }
            
        });
     
    }

    private IEnumerator SaveUserUID(string userId)
    {
        PlayerPrefs.SetString("UserUID", userId);
        PlayerPrefs.Save();
        Debug.Log($"UserUID saved: {userId}");
        yield return null;
    }

    public static string[] GetAllKeys()
    {
        // Набор ключей. Обычно Unity не предоставляет прямого способа их получить.
        return new string[]
        {
            // Вставьте предполагаемые ключи вручную, если их знаете.
            "UserUID"
        };
    }

    private async Task SignInAnonymouslyAsync()
    {
        try
        {
            Debug.Log("NewFirebase.FirebaseAuthManager: Attempting anonymous sign-in...");
            AuthResult result = await auth.SignInAnonymouslyAsync();
            //FirebaseUser result = await auth.SignInAnonymouslyAsync();

            if (result != null && result.User != null)
            //if (result != null && result.UserId != null)
            {
                userId = result.User.UserId;
                //userId = result.UserId;
                PlayerPrefs.SetString("UserUID", userId);
                //        PlayerPrefs.Save(); // Save вызывается автоматически Unity при завершении приложения
                Debug.Log($"NewFirebase.FirebaseAuthManager: Anonymous sign-in successful. UserUID saved: {userId}");
            }
            else
            {
                Debug.LogError("NewFirebase.FirebaseAuthManager: Anonymous sign-in result or user is null.");
            }
        }
        catch (Exception e)
        {
            Debug.LogError("NewFirebase.FirebaseAuthManager: Anonymous sign-in failed: " + e.Message);
        }
    }
}
