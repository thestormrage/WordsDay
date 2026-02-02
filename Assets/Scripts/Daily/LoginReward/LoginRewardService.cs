using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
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

    public int ComputeStreakFromLastLogin()
    {
        if (string.IsNullOrEmpty(_lastLoginDate))
        {
            _currentStreak = 0;
            return _currentStreak;
        }

        // Парсим и считаем неопределённую дату как UTC, чтобы не произошло смещения в ToUniversalTime
        if (!DateTime.TryParse(_lastLoginDate, null, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out DateTime lastLoginDate))
        {
            _currentStreak = 0;
            return _currentStreak;
        }

        DateTime today = DateTime.UtcNow.Date;
        DateTime last = lastLoginDate.Date; // уже в UTC благодаря DateTimeStyles
        int diff = (today - last).Days;

        if (diff == 0)
        {
            // Уже заходили сегодня — стрик не меняем
            return _currentStreak;
        }

        if (diff == 1)
        {
            // Заход вчера => продолжаем стрик: теперь текущий день соответствует next index
            _currentStreak++;
            return _currentStreak;
        }

        // Пропущены дни => сброс стрика
        _currentStreak = 0;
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
