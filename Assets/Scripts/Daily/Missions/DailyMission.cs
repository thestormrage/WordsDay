[System.Serializable]
public class DailyMission
{
    public DailyMissionTypes Type;
    public int Target;
    public int Progress;
    public int RewardCoins = 20;
    public bool RewardTaken;

    public bool IsCompleted => Progress >= Target;
    public DailyState State;

    public void AddProgress(int amount = 1)
    {
        if (IsCompleted) return;
        Progress += amount;
    }

}