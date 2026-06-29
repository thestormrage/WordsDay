using System;

public interface IAdsService
{
    void Initialize();
    void ShowBanner();
    void HideBanner();
    void TryShowInterstitial();
    void ShowRewarded(Action onRewardEarned);
}