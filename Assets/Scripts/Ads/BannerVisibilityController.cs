#if UNITY_ANDROID || UNITY_IOS

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BannerVisibilityController : MonoBehaviour
{
    [SerializeField] private BannerAdsManager bannerAdsManager;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject levelList;
    [SerializeField] private GameObject loader;

    private bool isBannerVisible;

    void Update()
    {
        //bool shouldShowBanner = mainMenu.activeSelf || levelList.activeSelf || loader.activeSelf;

        if (bannerAdsManager == null) return;

        bool shouldShowBanner =
            (mainMenu != null && mainMenu.activeSelf) ||
            (levelList != null && levelList.activeSelf);

        // 👇 если активен лоадер — баннер должен быть скрыт
        if (loader != null && loader.activeSelf)
            shouldShowBanner = false;

        if (shouldShowBanner && !isBannerVisible)
        {
            bannerAdsManager.ShowBanner();
            isBannerVisible = true;
        }
        else if (!shouldShowBanner && isBannerVisible)
        {
            bannerAdsManager.HideBanner();
            isBannerVisible = false;
        }
    }
}

#endif