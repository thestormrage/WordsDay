using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DayItemView : MonoBehaviour
{
    [SerializeField] TMP_Text _title;
    [SerializeField] TMP_Text _cointRewardQuantity;
    [SerializeField] TMP_Text _hintRewardQuantity;
    [SerializeField] Button _claimButton;
    [SerializeField] GameObject _claimedIcon;
    [SerializeField] GameObject _coinRewardContainer;
    [SerializeField] GameObject _hintRewardContainer;

    public event Action ClaimClicked;

    private void Awake()
    {
        _claimButton.onClick.AddListener(OnClaimClicked);
    }

    private void OnClaimClicked()
    {
        ClaimClicked?.Invoke();
    }

    private void OnDestroy()
    {
        _claimButton.onClick.RemoveListener(OnClaimClicked);
    }

    public void SetTitle(string title)
    {
        _title.text = title;
    }

    public void SetCointRewardQuantity(int cointRewardQuantity)
    {
        _cointRewardQuantity.text = "+" + cointRewardQuantity.ToString();
    }

    public void SetHintRewardQuantity(int hintRewardQuantity)
    {
        _hintRewardQuantity.text = "+" + hintRewardQuantity.ToString();
    }

    public void SetClaimable(bool canClaim)
    {
        _claimButton.gameObject.SetActive(canClaim);
    }

    public void SetClaimedIconState(bool state)
    {
        _claimedIcon.SetActive(state);
        _claimButton.gameObject.SetActive(!state);
    }

    public void SetClaimButtonInteractable(bool interactable)
    {
        _claimButton.gameObject.GetComponent<Button>().interactable = interactable;
    }

    public void ShowRewardByQuantity(int coinAmount, int hintAmount)
    {
        bool hasCoins = coinAmount > 0;
        bool hasHints = hintAmount > 0;
        
        _coinRewardContainer.SetActive(hasCoins);
        _hintRewardContainer.SetActive(hasHints);
    }
}
