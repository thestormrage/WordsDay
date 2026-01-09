using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class LoginRewardPresenter : MonoBehaviour
{
    [SerializeField] private LoginRewardBootstrap bootstrap;
    [SerializeField] DayItemView dayPrefab;
    [SerializeField] Transform daysGrid;

    public void Start()
    {
        GenerateDays();
    }

    public void GenerateDays()
    {
        foreach (var day in bootstrap.days)
        {
            var dayItem = Instantiate(dayPrefab, daysGrid);
            dayItem.SetCointRewardQuantity(1000);
        }
    }
}
