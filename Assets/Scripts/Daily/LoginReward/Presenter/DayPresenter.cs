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
    public event Action<int, int> RewardClaimed;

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
        //_model.SetClaimed(true);
        // Логика: Presenter вызывает сервис, сервис валидирует и помечает день как взятый,
        // возвращает вознаграждение. Presenter публикует результат.
        if (_rewardService.TryClaim(_model, out int coins, out int hints))
        {
            // Уведомляем внешний код, чтобы тот начислил ресурсы и сохранил прогресс
            RewardClaimed?.Invoke(coins, hints);
        }
        else
        {
            // Не удалось забрать — можно логировать или показать окно/тултип
            Debug.Log("Claim failed: day not available or already claimed.");
        }
    }

    private void UpdateView()
    {
        _view.SetTitle("День " + _model.dayIndex);
        _view.SetCointRewardQuantity(_model.coinsAmount);
        _view.SetHintRewardQuantity(_model.hintsAmount);
        _view.SetClaimedIconState(_model.isClaimed);
        _view.SetClaimButtonInteractable(!_model.isClaimed && _model.isAvailable);

        if(_model.Type == DayType.Normal)
        {
            _view.ShowRewardByQuantity(_model.coinsAmount, _model.hintsAmount);
        }
    }

    // 2. Метод для отписки (обязателен!)
    public void Dispose()
    {
        _model.DayChanged -= OnModelChanged;
        _view.ClaimClicked -= OnViewClicked;
    }
}
