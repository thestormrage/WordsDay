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
    [SerializeField] HintPopup hintPopup;

    private Dictionary<Day, DayItemView> _dayViews = new();

    private List<DayPresenter> _dayPresenters = new List<DayPresenter>();
    public LoginRewardService RewardService { get; private set; }
    public string _lastLoginDate;
    public int _currentStreak;

    public void Start()
    {
        if (DataPersistenceManager.instance.isDataLoaded)
        {
            GenerateDaysFromDayPresenters();
        }
        else
        {
            DataPersistenceManager.instance.OnDaysDataLoaded += GenerateDaysFromDayPresenters;
        }
    }

    public void GenerateDaysFromDayPresenters()
    {
        ClearDays();

        RewardService = new LoginRewardService(bootstrap.days, DataPersistenceManager.instance.gameData.lastLoginDate, DataPersistenceManager.instance.gameData.currentStreak);
        DateTime lastLoginDate = DateTime.Parse(DataPersistenceManager.instance.gameData.lastLoginDate);
        int streakDayIndex = RewardService.ComputeStreakFromLastLogin();

        //_lastLoginDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
        _currentStreak = streakDayIndex;



        foreach (var dayModel in bootstrap.days)
        {
            DayItemView prefab = dayModel.Type == DayType.SeventhDay ? day7Prefab : dayPrefab;
            Transform parent = dayModel.Type == DayType.SeventhDay ? days7Grid : daysGrid;
            var dayView = Instantiate(prefab, parent);

            var presenter = new DayPresenter(dayModel, dayView, RewardService);

            presenter.RewardClaimed += OnRewardClaimed;

            _dayPresenters.Add(presenter);
        }
    }

    private void ClearDays()
    {
        foreach (var presenter in _dayPresenters)
        {
            presenter.RewardClaimed -= OnRewardClaimed;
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

    private void OnRewardClaimed(int coins, int hints)
    {
        var gd = DataPersistenceManager.instance.gameData;
        if (gd == null) return;

        gd.coins += coins;
        gd.hintCount += hints;

        // Сохраняем изменения
        DataPersistenceManager.instance.SaveGame();

        // Уведомляем остальную систему. По необходимости расширить EventManager для передачи значений
        EventManager.OnCoinCollected();

        hintPopup.UpdateHintQuantity();
    }
}
