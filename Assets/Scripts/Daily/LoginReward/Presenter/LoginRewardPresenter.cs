using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using UnityEngine;
using static UnityEditor.Timeline.Actions.MenuPriority;

public class LoginRewardPresenter : MonoBehaviour, IDataPersistence
{
    [SerializeField] private LoginRewardBootstrap bootstrap;
    [SerializeField] DayItemView dayPrefab;
    [SerializeField] DayItemView day7Prefab;
    [SerializeField] Transform daysGrid;
    [SerializeField] Transform days7Grid;

    private Dictionary<Day, DayItemView> _dayViews = new();

    private List<DayPresenter> _dayPresenters = new List<DayPresenter>();
    public LoginRewardService RewardService { get; private set; }
    public string _lastLoginDate;
    public int _currentStreak;

    public void Start()
    {
        //GenerateDays();
        //GenerateDaysFromDayPresenters();

        // Если данные уже загружены — рисуем сразу
        if (DataPersistenceManager.instance.isDataLoaded)
        {
            GenerateDaysFromDayPresenters();
        }
        // Если нет — подписываемся и ждем сигнала
        else
        {
            DataPersistenceManager.instance.OnDaysDataLoaded += GenerateDaysFromDayPresenters;
        }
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
        dayView.SetClaimable(!day.isClaimed);
        dayView.SetClaimedIconState(day.isClaimed);
    }

    private void OnClaimClicked(Day day)
    {
        //if (!day.isAvailable || day.isClaimed)
        //    return;
        
        day.SetClaimed(true);
    }

    public void GenerateDaysFromDayPresenters()
    {
        ClearDays();

        RewardService = new LoginRewardService(bootstrap.days, DataPersistenceManager.instance.gameData.lastLoginDate, DataPersistenceManager.instance.gameData.currentStreak);
        DateTime lastLoginDate = DateTime.Parse(DataPersistenceManager.instance.gameData.lastLoginDate);
        //int streakDayIndex = RewardService.CheckStreakByLastLoginDate(DataPersistenceManager.instance.gameData.currentStreak, lastLoginDate);
        int streakDayIndex = RewardService.ComputeStreakFromLastLogin();

        //_lastLoginDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
        _currentStreak = streakDayIndex;



        foreach (var dayModel in bootstrap.days)
        {
            DayItemView prefab = dayModel.Type == DayType.SeventhDay ? day7Prefab : dayPrefab;
            Transform parent = dayModel.Type == DayType.SeventhDay ? days7Grid : daysGrid;
            var dayView = Instantiate(prefab, parent);

            var presenter = new DayPresenter(dayModel, dayView, RewardService);

            _dayPresenters.Add(presenter);
        }
    }

    private void ClearDays()
    {
        foreach (var presenter in _dayPresenters)
        {
            presenter.Dispose();
        }
        _dayPresenters.Clear();
    }

    private void OnDestroy()
    {
        ClearDays();
        DataPersistenceManager.instance.OnDaysDataLoaded -= GenerateDaysFromDayPresenters;
    }

    public void LoadData(GameData data)
    {
        _currentStreak = data.currentStreak;
        _lastLoginDate = data.lastLoginDate;
    }

    public void SaveData(GameData data)
    {
        data.currentStreak = _currentStreak;
        data.lastLoginDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
    }
}
