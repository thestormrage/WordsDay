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

    public void SetTitle(string title)
    {
        _title.text = title;
    }

    public void SetCointRewardQuantity(int cointRewardQuantity)
    {
        _cointRewardQuantity.text = cointRewardQuantity.ToString();
    }

    public void SethintRewardQuantity(int hintRewardQuantity)
    {
        _hintRewardQuantity.text = hintRewardQuantity.ToString();
    }

    public void SetClaimable(bool canClaim)
    {
        _claimButton.interactable = canClaim;
    }

    public void SetClaimedIconState(bool state)
    {
        _claimedIcon.SetActive(state);
    }
}
