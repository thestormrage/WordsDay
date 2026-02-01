using System;
using System.Collections.Generic;

public enum DayType { Normal, SeventhDay }

[System.Serializable]
public class Day
{
    public event Action DayChanged;

    public int dayIndex;
    public bool isClaimed;
    public bool isAvailable;
    public List<Reward> rewards;
    public int streak;
    public DayType Type = DayType.Normal;
    public int coinsAmount;
    public int hintsAmount;

    public void SetClaimed(bool isClaimed)
    {
        this.isClaimed = isClaimed;
        UpdateDay();
    }

    public void SetDayIndex(int index)
    {
        this.dayIndex = index;
        UpdateDay();
    }

    public void UpdateDay()
    {
        DayChanged?.Invoke();
    }

    public void SetIsAvailable(bool isAvailable)
    {
        this.isAvailable = isAvailable;
        UpdateDay();
    }
}
