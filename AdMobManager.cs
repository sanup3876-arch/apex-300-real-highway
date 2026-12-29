using System;
using UnityEngine;

public class AdMobManager : MonoBehaviour
{
    [Header("Ad Unit IDs (Test IDs - Replace with yours)")]
    public string rewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917";
    public string interstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712";

    public void ShowRewardedRevive(Action onRewardEarned)
    {
        Debug.Log($"[AdMob] Showing Rewarded Revive Ad ({rewardedAdUnitId})");
        onRewardEarned?.Invoke();
    }

    public void ShowRewardedDoubleCoins(Action onRewardEarned)
    {
        Debug.Log($"[AdMob] Showing Rewarded 2x Coins Ad ({rewardedAdUnitId})");
        onRewardEarned?.Invoke();
    }

    public void ShowInterstitialAfterRace()
    {
        Debug.Log($"[AdMob] Showing Interstitial Ad ({interstitialAdUnitId})");
    }
}
