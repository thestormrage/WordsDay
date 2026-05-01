using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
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

    public int ComputeStreakFromLastLogin()
    {
        if (string.IsNullOrEmpty(_lastLoginDate))
        {
            _currentStreak = 1;
            ResetAllDays();
            return _currentStreak;
        }

        // Парсим и считаем неопределённую дату как UTC, чтобы не произошло смещения в ToUniversalTime
        if (!DateTime.TryParse(_lastLoginDate, null, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out DateTime lastLoginDate))
        {
            _currentStreak = 1;
            ResetAllDays();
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

            if (_currentStreak > 7)
            {
                _currentStreak = 1;
                ResetAllDays();
            }

            return _currentStreak;
        }

        // Пропущены дни => сброс стрика
        _currentStreak = 1;
        ResetAllDays();
        return _currentStreak;
    }

    public void SetDayByStreak(Day day, int streak) {
        // Определяем индекс "текущего дня" для интерфейса.
        // Если streak == 0 (новый/сброшенный), считаем текущим первый день.
        //int currentIndex = streak <= 0 ? 1 : streak;
        int currentIndex = streak;

        // Дни с индексом <= currentIndex считаем доступными (можно брать или уже взяли раньше).
        // Дни с индексом > currentIndex — недоступны (будущие).
        if (day.dayIndex <= currentIndex)
        {
            day.SetIsAvailable(true);
        }
        else
        {
            day.SetIsAvailable(false);
        }
    }

    public int GetStreak() {
        return _currentStreak;
    }

    public void ResetAllDays()
    {
        if (_days == null || _days.Count == 0)
            return;

        foreach (var d in _days)
        {
            d.SetClaimed(false);
            d.SetIsAvailable(false);
        }
    }

    public bool TryClaim(Day day, out int coins, out int hints)
    {
        coins = 0;
        hints = 0;

        if (day == null)
            return false;

        // Валидируем бизнес-правила: день доступен и ещё не взят
        if (!day.isAvailable || day.isClaimed)
            return false;

        // Помечаем как взятое (модель оповестит презентер)
        day.SetClaimed(true);

        // Готовим вознаграждение
        coins = day.coinsAmount;
        hints = day.hintsAmount;

        // Здесь можно добавить дополнительные побочные эффекты,
        // например логирование, триггеры аналитики и т.д.

        return true;
    }
}
