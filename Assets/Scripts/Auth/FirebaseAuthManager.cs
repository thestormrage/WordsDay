#if UNITY_ANDROID || UNITY_IOS

using Firebase.Auth;
using System;
using UnityEngine;
using System.Threading.Tasks;

public class FirebaseAuthManager : MonoBehaviour
{
    private FirebaseAuth auth;
    public string userId;

    private async void Start()
    {
        await InitilizeManager.FirebaseReady;

        auth = FirebaseAuth.DefaultInstance;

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

        if (PlayerPrefs.HasKey("UserUID"))
        {
            userId = PlayerPrefs.GetString("UserUID");
            Debug.Log($"User UID loaded: {userId}");
        }
        else
        {
            await SignInAnonymouslyAsync();
        }
    }

    public static string[] GetAllKeys()
    {
        return new string[]
        {
            "UserUID"
        };
    }

    private async Task SignInAnonymouslyAsync()
    {
        try
        {
            Debug.Log("NewFirebase.FirebaseAuthManager: Attempting anonymous sign-in...");
            AuthResult result = await auth.SignInAnonymouslyAsync();

            if (result != null && result.User != null)
            {
                userId = result.User.UserId;
                PlayerPrefs.SetString("UserUID", userId);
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

#endif
