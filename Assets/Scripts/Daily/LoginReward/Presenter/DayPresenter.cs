using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class DayPresenter : IDisposable
{
    private readonly Day _model;
    private readonly DayItemView _view;

    // Конструктор получает пару Модель + View
    public DayPresenter(Day model, DayItemView view)
    {
        _model = model;
        _view = view;

        // 1. Подписка
        _model.DayChanged += OnModelChanged;
        _view.ClaimClicked += OnViewClicked;

        // Первичная инициализация
        UpdateView();
    }

    // Обработчик события (теперь это именованный метод!)
    private void OnModelChanged()
    {
        UpdateView();
    }

    private void OnViewClicked()
    {
        _model.SetClaimed(true);
    }

    private void UpdateView()
    {
        _view.SetTitle("День " + _model.dayIndex);
        _view.SetCointRewardQuantity(_model.coinsAmount);
        _view.SetHintRewardQuantity(_model.hintsAmount);
        _view.SetClaimable(!_model.isClaimed);
        _view.SetClaimedIconState(_model.isClaimed);
    }

    // 2. Метод для отписки (обязателен!)
    public void Dispose()
    {
        _model.DayChanged -= OnModelChanged;
        _view.ClaimClicked -= OnViewClicked;
    }
}
