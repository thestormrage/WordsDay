using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class LoginRewardPresenter : MonoBehaviour
{
    [SerializeField] private LoginRewardBootstrap bootstrap;
    [SerializeField] GameObject dayPrefab;
    [SerializeField] Transform daysGrid;

    public void Start()
    {
        GenerateDays();
    }

    public void GenerateDays()
    {
        foreach (var day in bootstrap.days)
        {
            Instantiate(dayPrefab, daysGrid);
        }
    }
}
