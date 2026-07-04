using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoginRewardBootstrap : MonoBehaviour, IDataPersistence
{
    [Header("Настройки наград для каждого дня (ровно 7)")]
    [SerializeField] private List<Reward> rewards;
    public List<Day> days { get; private set; } = new List<Day>();

    private void Awake()
    {
        if(days == null || days.Count == 0)
        {
            generateDays();
        }
    }

    public void LoadData(GameData data)
    {
        if (data.days.Count == 0) 
        {
            generateDays();
            return;
        }
        days = data.days;
    }

    public void SaveData(GameData data)
    {
        data.days = days;
    }

    private void generateDays()
    {
        days = new List<Day>();

        for (int i = 0; i < 7; i++)
        {
            var day = new Day();
            day.dayIndex = i + 1;

            if (i == 6)
            {
                day.Type = DayType.SeventhDay;
            }

            if (i < rewards.Count)
            {
                day.coinsAmount = rewards[i].coins;
                day.hintsAmount = rewards[i].hints;
            }
            else
            {
                Debug.LogWarning($"Настройка для дня {i + 1} не найдена в rewardsSettings!");
            }

            days.Add(day);
        }
    }
}
