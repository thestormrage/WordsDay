using System;
using UnityEngine;
using YG;

public class WebAdsService : MonoBehaviour, IAdsService
{
    public void Initialize()
    {
        Debug.Log("[WebAds] Реклама инициализирована локально.");
    }

    public void ShowRewarded(Action onRewardEarned)
    {
        string id = "coin";

        YG2.RewardedAdvShow(id, onRewardEarned);
    }

    public void TryShowInterstitial() { Debug.Log("[WebAds] Пропуск интерстишиала."); }
    public void ShowBanner() { }
    public void HideBanner() { }
}