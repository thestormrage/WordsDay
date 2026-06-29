#if UNITY_ANDROID || UNITY_IOS

using System;
using UnityEngine;
using UnityEngine.Advertisements;

// Класс существует только при компиляции под мобилки
public class MobileAdsService : MonoBehaviour, IAdsService, IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
{
    [Header("Game IDs")]
    [SerializeField] private string androidGameId = "5961409";
    [SerializeField] private string iosGameId = "5961408";
    [SerializeField] private bool testMode = true;

    [Header("Ad Settings")]
    [SerializeField] private BannerPosition bannerPosition = BannerPosition.BOTTOM_CENTER;
    [SerializeField] private int showEveryNLevels = 10;

    // Стандартные Placement IDs из твоего старого кода
    private readonly string bannerAdUnitId = "Banner_Android";
    private readonly string interstitialAdUnitId = "Interstitial_Android";
    private readonly string rewardedAdUnitId = "Rewarded_Android";

    // Состояние
    private Action pendingRewardCallback;
    private int levelsCompleted = 0;
    private bool isInterstitialLoaded = false;
    private bool isRewardedLoaded = false;

    // --- РЕАЛИЗАЦИЯ ИНТЕРФЕЙСА IAdsService ---

    public void Initialize()
    {
        string gameId = "";
#if UNITY_ANDROID
        gameId = androidGameId;
#elif UNITY_IOS
        gameId = iosGameId;
#endif
        if (!Advertisement.isInitialized && Advertisement.isSupported)
        {
            Advertisement.Initialize(gameId, testMode, this);
        }
    }

    public void ShowBanner()
    {
        if (Advertisement.isInitialized)
        {
            Advertisement.Banner.SetPosition(bannerPosition);
            Advertisement.Banner.Show(bannerAdUnitId);
        }
    }

    public void HideBanner()
    {
        Advertisement.Banner.Hide();
    }

    public void TryShowInterstitial()
    {
        levelsCompleted++;
        if (levelsCompleted % showEveryNLevels != 0) return;

        if (isInterstitialLoaded)
        {
            Advertisement.Show(interstitialAdUnitId, this);
            isInterstitialLoaded = false; // Сбрасываем флаг после показа
        }
        else
        {
            Debug.Log("Interstitial not loaded yet — loading now");
            Advertisement.Load(interstitialAdUnitId, this);
        }
    }

    public void ShowRewarded(Action onRewardEarned)
    {
        if (isRewardedLoaded)
        {
            pendingRewardCallback = onRewardEarned;
            Advertisement.Show(rewardedAdUnitId, this);
            isRewardedLoaded = false; // Сбрасываем флаг после показа
        }
        else
        {
            Debug.LogWarning("Rewarded Ad not loaded yet. Trying to reload...");
            Advertisement.Load(rewardedAdUnitId, this);
        }
    }

    // --- КОЛЛБЭКИ ИНИЦИАЛИЗАЦИИ ---

    public void OnInitializationComplete()
    {
        Debug.Log("Unity Ads initialized successfully. Loading ads...");
        
        // Заранее грузим Interstitial и Rewarded
        Advertisement.Load(interstitialAdUnitId, this);
        Advertisement.Load(rewardedAdUnitId, this);

        // Заранее грузим баннер
        BannerLoadOptions options = new BannerLoadOptions
        {
            loadCallback = () => Debug.Log("Banner loaded"),
            errorCallback = (msg) => Debug.LogError($"Banner load error: {msg}")
        };
        Advertisement.Banner.Load(bannerAdUnitId, options);
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.LogError($"Unity Ads Init Failed: {error} - {message}");
    }

    // --- КОЛЛБЭКИ ЗАГРУЗКИ ---

    public void OnUnityAdsAdLoaded(string placementId)
    {
        Debug.Log($"Ad loaded: {placementId}");
        if (placementId == interstitialAdUnitId) isInterstitialLoaded = true;
        if (placementId == rewardedAdUnitId) isRewardedLoaded = true;
    }

    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        Debug.LogError($"Failed to load {placementId}: {error} - {message}");
    }

    // --- КОЛЛБЭКИ ПОКАЗА ---

    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        // Если это была реклама за вознаграждение и игрок досмотрел до конца
        if (placementId == rewardedAdUnitId && showCompletionState == UnityAdsShowCompletionState.COMPLETED)
        {
            Debug.Log("Rewarded ad watched completely!");
            pendingRewardCallback?.Invoke();
            pendingRewardCallback = null;
        }

        Debug.Log($"Ad completed: {placementId}. Loading next...");
        Advertisement.Load(placementId, this); // Сразу подгружаем следующую рекламу
    }

    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        Debug.LogError($"Show failed for {placementId}: {error} - {message}");
        Advertisement.Load(placementId, this); // Пробуем загрузить снова
    }

    public void OnUnityAdsShowStart(string placementId) { }
    public void OnUnityAdsShowClick(string placementId) { }
}
#endif