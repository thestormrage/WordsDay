using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoginRewardService
{
    private readonly List<Day> _days;
    public string _lastLoginDate;
    public int _currentStreak;

    public LoginRewardService(
        List<Day> days,
        string lastLoginDate,
        int currentStreak)
    {
        _days = days;
        _lastLoginDate = lastLoginDate;
        _currentStreak = currentStreak;
    }

    public int CheckStreakByLastLoginDate(int streak, DateTime lastLoginDate)
    {
        DateTime today = DateTime.UtcNow;

        if((today - lastLoginDate).Days > 1 || lastLoginDate == null)
        {
            return 0;
        }

        streak++;
        _currentStreak = streak;

        return _currentStreak;
    }

    public void SetDayByStreak(Day day, int streak) {
        if (streak == 0) {
            day.isClaimed = false;
        }

        if (day.dayIndex < streak)
        {
            // Прошедшие дни
            //day.SetClaimed(true);
            day.SetIsAvailable(false);
        }
        else if (day.dayIndex == streak)
        {
            // Текущий день
            //day.SetClaimed(false);
            day.SetIsAvailable(true);
        }
        else
        {
            // Будущие дни
            //day.SetClaimed(false);
            day.SetIsAvailable(false);
        }
    }

    public int GetStreak() {
        return _currentStreak;
    }
}
