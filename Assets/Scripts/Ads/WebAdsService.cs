using System;
using UnityEngine;
using YG;

public class WebAdsService : MonoBehaviour, IAdsService
{
    private int levelsCompleted = 0;
    private int showEveryNLevels = 10;

    public void Initialize(){}

    public void ShowRewarded(Action onRewardEarned)
    {
        string id = "coin";

        YG2.RewardedAdvShow(id, onRewardEarned);
    }

    public void TryShowInterstitial() {
        levelsCompleted++;

        if (levelsCompleted % showEveryNLevels != 0)
        {
            return;
        }
        
        YG2.InterstitialAdvShow();
    }
    public void ShowBanner() { }
    public void HideBanner() { }
}