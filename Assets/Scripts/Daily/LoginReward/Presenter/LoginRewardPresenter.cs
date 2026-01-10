using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using static UnityEditor.Timeline.Actions.MenuPriority;

public class LoginRewardPresenter : MonoBehaviour
{
    [SerializeField] private LoginRewardBootstrap bootstrap;
    [SerializeField] DayItemView dayPrefab;
    [SerializeField] Transform daysGrid;

    private Dictionary<Day, DayItemView> _dayViews = new();

    public void Start()
    {
        GenerateDays();
    }

    public void GenerateDays()
    {
        foreach (var day in bootstrap.days)
        {
            var dayItem = Instantiate(dayPrefab, daysGrid);

            _dayViews.Add(day, dayItem);

            UpdateView(day, dayItem);

            dayItem.ClaimClicked += () => OnClaimClicked(day);
            day.DayChanged += () => OnDayChanged(day);
        }
    }

    private void OnDayChanged(Day day)
    {
        if (_dayViews.TryGetValue(day, out var view))
        {
            UpdateView(day, view);
        }
    }

    public void UpdateView(Day day, DayItemView dayView)
    {
        dayView.SetTitle("День " + day.dayIndex);
        dayView.SetCointRewardQuantity(1000);
        dayView.SetHintRewardQuantity(250);
        dayView.SetClaimable(true);
        dayView.SetClaimedIconState(false);
    }

    private void OnClaimClicked(Day day)
    {
        //if (!day.isAvailable || day.isClaimed)
        //    return;
        Debug.Log("Нажали кнопку: " + day.dayIndex);

        day.SetClaimed(true);
    }
}
