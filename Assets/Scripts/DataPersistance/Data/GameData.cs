using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameData
{
    public int currentLevel;
    public int coins;
    public string currentWord;
    public bool isLevelDone;
    public int hintIndex;
    public int hintCount;

    public List<DailyMission> dailyMissions;
    public string dailyMissionsDate;

    public List<Day> days;
    public int currentStreak;
    public string lastLoginDate;


    public GameData()
    {
        currentLevel = 1;
        coins = 0;
        currentWord = "";
        isLevelDone = true;
        hintIndex = 0;
        hintCount = 5;

        dailyMissions = new List<DailyMission>();
        dailyMissionsDate = DateTime.UtcNow.ToString("yyyy-MM-dd");

        days = new List<Day>();
        currentStreak = 1;
        lastLoginDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
    }

}