using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class DayPresenter : IDisposable
{
    private readonly Day _model;
    private readonly DayItemView _view;
    private readonly LoginRewardService _rewardService;

    // Конструктор получает пару Модель + View
    public DayPresenter(Day model, DayItemView view, LoginRewardService rewardService)
    {
        _model = model;
        _view = view;
        _rewardService = rewardService;

        _model.DayChanged += OnModelChanged;
        _view.ClaimClicked += OnViewClicked;

        _rewardService.SetDayByStreak(_model, _rewardService.GetStreak());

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
        //_view.SetClaimable(_model.isAvailable);
        _view.SetClaimedIconState(_model.isClaimed);
        _view.SetClaimButtonInteractable(!_model.isClaimed && _model.isAvailable);
    }

    // 2. Метод для отписки (обязателен!)
    public void Dispose()
    {
        _model.DayChanged -= OnModelChanged;
        _view.ClaimClicked -= OnViewClicked;
    }
}
