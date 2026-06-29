#if UNITY_ANDROID || UNITY_IOS

using UnityEngine;
using UnityEngine.Advertisements;

public class RewardedAdsManager : MonoBehaviour, IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
{
    [SerializeField] string androidGameId = "5961409"; // твой Game ID
    [SerializeField] string iosGameId = "5961408";
    [SerializeField] bool testMode = true;

    private string adUnitId = "Rewarded_Android"; // стандартный ID для rewarded рекламы
    private string gameId;

    private bool adLoaded = false;

    public static RewardedAdsManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

#if UNITY_ANDROID
        gameId = androidGameId;
#elif UNITY_IOS
        gameId = iosGameId;
#endif
        Advertisement.Initialize(gameId, testMode, this);
    }

    public void OnInitializationComplete()
    {
        Debug.Log("Rewarded Ads initialized.");
        LoadAd();
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.LogError($"Unity Ads Initialization Failed: {error} - {message}");
    }

    public void LoadAd()
    {
        Debug.Log("Loading Rewarded Ad...");
        Advertisement.Load(adUnitId, this);
    }

    public void OnUnityAdsAdLoaded(string placementId)
    {
        Debug.Log("Rewarded ad loaded successfully!");
        adLoaded = true;
    }

    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        Debug.LogError($"Rewarded ad failed to load: {error} - {message}");
        adLoaded = false;
    }

    public void ShowAd(System.Action onRewardEarned)
    {
        if (!adLoaded)
        {
            Debug.Log("Rewarded ad not loaded yet. Trying to reload...");
            LoadAd();
            return;
        }

        this.onRewardEarned = onRewardEarned;
        Advertisement.Show(adUnitId, this);
    }

    private System.Action onRewardEarned;

    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        if (placementId.Equals(adUnitId) && showCompletionState == UnityAdsShowCompletionState.COMPLETED)
        {
            Debug.Log("Rewarded ad watched completely!");
            onRewardEarned?.Invoke();
        }

        // Подгружаем новую рекламу
        LoadAd();
    }

    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        Debug.LogError($"Failed to show ad: {error} - {message}");
        LoadAd();
    }

    public void OnUnityAdsShowStart(string placementId) { }
    public void OnUnityAdsShowClick(string placementId) { }
}

#endif
