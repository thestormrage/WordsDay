using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoginRewardBootstrap : MonoBehaviour
{
    public List<Day> days { get; private set; }

    private void Awake()
    {
        days = new List<Day>();

        for (int i = 0; i < 7; i++)
        {
            var day = new Day();
            day.dayIndex = i + 1;
            days.Add(day);
            //days[i].rewards = new List<Reward>();
            //days[i].rewards.Add(new Reward(RewardType.Coin,100));
        }
    }
}
