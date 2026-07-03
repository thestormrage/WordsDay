using System;
using UnityEngine;
using YG;

public class WebAdsService : MonoBehaviour, IAdsService
{
    private int levelsCompleted = 0;
    private int showEveryNLevels = 3;

    public void Initialize()
    {
        Debug.Log("[WebAds] Реклама инициализирована локально.");
    }

    public void ShowRewarded(Action onRewardEarned)
    {
        string id = "coin";

        YG2.RewardedAdvShow(id, onRewardEarned);
    }

    public void TryShowInterstitial() {
        levelsCompleted++;

        if (levelsCompleted % showEveryNLevels != 0)
        {
            Debug.Log($"[WebAds] Пропуск интерстишиала. Пройден уровень {levelsCompleted}. Показ каждый {showEveryNLevels}-й уровень.");
            return;
        }

        Debug.Log("[WebAds] Запрос показа интерстишиала через PluginYG 2.0");

        YG2.InterstitialAdvShow();
    }
    public void ShowBanner() { }
    public void HideBanner() { }
}