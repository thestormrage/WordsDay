using UnityEngine;
using System;

public class WebAdsService : MonoBehaviour, IAdsService
{
    public void Initialize()
    {
        Debug.Log("[WebAds] Реклама инициализирована локально.");
    }

    public void ShowRewarded(Action onRewardEarned)
    {
        Debug.Log("[WebAds] Имитация просмотра рекламы. Выдаем награду.");
        // В будущем здесь можно вызвать SDK Яндекс.Игр или VK
        onRewardEarned?.Invoke();
    }

    public void TryShowInterstitial() { Debug.Log("[WebAds] Пропуск интерстишиала."); }
    public void ShowBanner() { }
    public void HideBanner() { }
}