using System;
using System.Collections.Generic;

[Serializable]
public enum RewardType
{
    Coin,
    Hint
}

[Serializable]
public class Reward
{
    public RewardType _type;
    public int _amount;
    public int coins;
    public int hints;

    public Reward(RewardType type, int amount)
    {
        _type = type;
        _amount = amount;
    }
}
