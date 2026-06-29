using UnityEngine;

public class GameServices : MonoBehaviour
{
    public static GameServices Instance { get; private set; }

    public IAdsService Ads { get; private set; }
    public IAuthService Auth { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        ResolveDependencies();
    }

    private void ResolveDependencies()
    {
#if UNITY_WEBGL || UNITY_EDITOR
        Ads = gameObject.AddComponent<WebAdsService>();
        // Auth = gameObject.AddComponent<LocalAuthService>(); // (твой скрипт для генерации GUID)
#elif UNITY_ANDROID || UNITY_IOS
        // Добавляем компоненты для мобилок
        Ads = gameObject.AddComponent<MobileAdsService>();
        // Auth = gameObject.AddComponent<FirebaseAuthManager>();
#endif

        Ads.Initialize();
    }
}