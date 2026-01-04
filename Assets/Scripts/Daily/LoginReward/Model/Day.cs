using System.Collections.Generic;

[System.Serializable]
public class Day
{
    public int dayIndex;
    public bool isClaimed;
    public bool isAvailable;
    public List<Reward> rewards;
    public int streak;
}
