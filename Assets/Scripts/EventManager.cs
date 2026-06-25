using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public static class EventManager
{
    //public delegate void CoinCollected();
    //public static event CoinCollected OnCoinCollected;
    public static event UnityAction CoinCollected;
    public static void  OnCoinCollected() => CoinCollected?.Invoke();

    public static event UnityAction DataLoaded;
    public static void OnDataLoaded() => DataLoaded?.Invoke();

    public static event UnityAction<DailyMission> MissionUpdated;
    public static void OnMissionUpdated(DailyMission mission) => MissionUpdated?.Invoke(mission);

    // Событие изменения количества монет
    public static event UnityAction<int> CoinsChanged;
    public static void OnCoinsChanged(int newValue) => CoinsChanged?.Invoke(newValue);

    // Событие изменения количества подсказок
    public static event UnityAction<int> HintsChanged;
    public static void OnHintsChanged(int newValue) => HintsChanged?.Invoke(newValue);



    //public static void CoinCollectedEvent()
    //{
    //    if (OnCoinCollected != null)
    //    {
    //        OnCoinCollected();
    //    }
    //}
}
