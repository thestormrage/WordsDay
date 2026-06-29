#if UNITY_ANDROID || UNITY_IOS

using UnityEngine;
using Firebase;
using System.Threading.Tasks;
using System;

public class InitilizeManager : MonoBehaviour
{
    public static event Action OnFirebaseInitialized;
    public GameObject LoadingScreen;

    private static TaskCompletionSource<bool> _firebaseReady = new TaskCompletionSource<bool>();
    public static Task FirebaseReady => _firebaseReady.Task;

    async void Awake()
    {
        try
        {
            await InitializeFirebaseAsync();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Firebase initialization failed: {ex}");
            _firebaseReady.SetException(ex);
        }
    }

    private async Task InitializeFirebaseAsync()
    {
        var dependencyStatus = await FirebaseApp.CheckAndFixDependenciesAsync();

        if (dependencyStatus == DependencyStatus.Available)
        {
            Debug.Log("Firebase initialized successfully.");
            _firebaseReady.SetResult(true);
        }
        else
        {
            throw new Exception($"Firebase dependencies are not available: {dependencyStatus}");
        }
    }
}

#endif
