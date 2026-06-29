#if UNITY_ANDROID || UNITY_IOS

using UnityEngine;
using UnityEngine.Advertisements;

public class BannerAdsManager : MonoBehaviour, IUnityAdsInitializationListener
{
    [SerializeField] string androidGameId = "5961409";  // <-- вставь ID из Unity Dashboard
    [SerializeField] string iosGameId = "5961408";
    [SerializeField] bool testMode = true; // пока не опубликовал — держи включенным

    [SerializeField] BannerPosition bannerPosition = BannerPosition.BOTTOM_CENTER; // можно TOP_CENTER, BOTTOM_LEFT и т.д.

    string gameId;
    string bannerAdUnitId = "Banner_Android"; // стандартный ID баннера в Unity Dashboard

    void Awake()
    {
#if UNITY_ANDROID
        gameId = androidGameId;
#elif UNITY_IOS
        gameId = iosGameId;
#endif

        Advertisement.Initialize(gameId, testMode, this);
    }

    public void OnInitializationComplete()
    {
        Debug.Log("Unity Ads initialized. Loading banner...");
        Advertisement.Banner.SetPosition(bannerPosition);
        LoadBanner();
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.LogError($"Unity Ads Initialization Failed: {error} - {message}");
    }

    void LoadBanner()
    {
        BannerLoadOptions options = new BannerLoadOptions
        {
            loadCallback = OnBannerLoaded,
            errorCallback = OnBannerError
        };

        Advertisement.Banner.Load(bannerAdUnitId, options);
    }

    void OnBannerLoaded()
    {
        Debug.Log("Banner loaded successfully!");
        //ShowBanner();
    }

    void OnBannerError(string message)
    {
        Debug.LogError($"Banner Load Failed: {message}");
    }

    public void ShowBanner()
    {
        Advertisement.Banner.SetPosition(bannerPosition);
        BannerOptions options = new BannerOptions
        {
            clickCallback = OnBannerClicked,
            hideCallback = OnBannerHidden,
            showCallback = OnBannerShown
        };

        Advertisement.Banner.Show(bannerAdUnitId, options);
    }

    void OnBannerClicked()
    {
        Debug.Log("Banner clicked!");
    }

    void OnBannerHidden()
    {
        Debug.Log("Banner hidden");
    }

    void OnBannerShown()
    {
        Debug.Log("Banner displayed");
    }

    public void HideBanner()
    {
        Advertisement.Banner.Hide();
    }
}

#endif