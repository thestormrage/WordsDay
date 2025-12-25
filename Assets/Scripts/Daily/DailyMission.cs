
    

    [System.Serializable]
    public class DailyMission
    {
        public DailyMissionTypes Type;
        public int Target;
        public int Progress;
        public int RewardCoins;
    public bool RewardTaken;

    public bool IsCompleted => Progress >= Target;

    public void AddProgress(int amount = 1)
    {
        if (IsCompleted) return;
        Progress += amount;
    }

}