#if UNITY_ANDROID || UNITY_IOS

using UnityEngine;
using UnityEngine.Advertisements;

public class InterstitialAdsManager : MonoBehaviour,
    IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
{
    [SerializeField] private string androidGameId = "5961409";
    [SerializeField] private string iosGameId = "5961408";
    [SerializeField] private bool testMode = true;
    [SerializeField] private int showEveryNLevels = 10;

    private string gameId;
    private string interstitialAdUnitId = "Interstitial_Android";

    private int levelsCompleted = 0;
    private bool isLoaded = false;

    void Awake()
    {
#if UNITY_ANDROID
        gameId = androidGameId;
#elif UNITY_IOS
        gameId = iosGameId;
#endif
        Advertisement.Initialize(gameId, testMode, this);
    }

    // IUnityAdsInitializationListener
    public void OnInitializationComplete()
    {
        Debug.Log("Ads initialized");
        LoadAd();
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.LogError($"Init failed: {error} - {message}");
    }

    // Load / callbacks
    public void LoadAd()
    {
        isLoaded = false;
        Debug.Log("Loading interstitial...");
        Advertisement.Load(interstitialAdUnitId, this);
    }

    public void OnUnityAdsAdLoaded(string placementId)
    {
        if (placementId == interstitialAdUnitId)
        {
            Debug.Log("Interstitial loaded");
            isLoaded = true;
        }
    }

    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        Debug.LogWarning($"Failed to load {placementId}: {error} - {message}");
        isLoaded = false;
        // можно попробовать ретрай через некоторое врем€
    }

    // Show / callbacks
    public void TryShowAdAfterLevel()
    {
        levelsCompleted++;

        if (levelsCompleted % showEveryNLevels != 0) return;

        if (!Advertisement.isInitialized)
        {
            Debug.Log("Ads not initialized yet");
            return;
        }

        if (isLoaded)
        {
            Advertisement.Show(interstitialAdUnitId, this);
            // при показе isLoaded станет false после OnUnityAdsShowComplete/Failure при желании
            isLoaded = false;
        }
        else
        {
            Debug.Log("Interstitial not loaded yet Ч loading now");
            LoadAd();
        }
    }

    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        Debug.LogError($"Show failed: {error} - {message}");
        LoadAd(); // подгружаем следующую
    }

    public void OnUnityAdsShowStart(string placementId) { }
    public void OnUnityAdsShowClick(string placementId) { }

    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        if (placementId == interstitialAdUnitId)
        {
            Debug.Log("Interstitial completed");
            LoadAd(); // сразу подгружаем следующий
        }
    }
}

#endif
