using System.Collections.Generic;

public class Reward
{
    public RewardType _type;
    public int _amount;

    public Reward(RewardType type, int amount)
    {
        _type = type;
        _amount = amount;
    }
}
