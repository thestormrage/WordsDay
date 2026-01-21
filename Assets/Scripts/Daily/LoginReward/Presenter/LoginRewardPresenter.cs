using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using UnityEngine;
using static UnityEditor.Timeline.Actions.MenuPriority;

public class LoginRewardPresenter : MonoBehaviour
{
    [SerializeField] private LoginRewardBootstrap bootstrap;
    [SerializeField] DayItemView dayPrefab;
    [SerializeField] DayItemView day7Prefab;
    [SerializeField] Transform daysGrid;
    [SerializeField] Transform days7Grid;

    private Dictionary<Day, DayItemView> _dayViews = new();

    private List<DayPresenter> _dayPresenters = new List<DayPresenter>();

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
        // Сначала очищаем старые, если метод вызывается повторно
        ClearDays();

        foreach (var dayModel in bootstrap.days)
        {
            DayItemView prefab = dayModel.Type == DayType.SeventhDay ? day7Prefab : dayPrefab;
            Transform parent = dayModel.Type == DayType.SeventhDay ? days7Grid : daysGrid;
            var dayView = Instantiate(prefab, parent);


            // Создаем Презентер для одного дня
            // Он сам внутри подпишется на события
            var presenter = new DayPresenter(dayModel, dayView);

            // Сохраняем его в список, чтобы потом можно было отписаться
            _dayPresenters.Add(presenter);
        }
    }

    private void ClearDays()
    {
        foreach (var presenter in _dayPresenters)
        {
            presenter.Dispose(); // <--- ВОТ ЗДЕСЬ ПРОИСХОДИТ ОТПИСКА
        }
        _dayPresenters.Clear();

        // Тут можно еще удалить сами объекты View со сцены, если нужно
    }

    // Если этот скрипт (Main Presenter) уничтожается (смена сцены и т.д.)
    private void OnDestroy()
    {
        ClearDays();
        DataPersistenceManager.instance.OnDaysDataLoaded -= GenerateDaysFromDayPresenters;
    }
}
