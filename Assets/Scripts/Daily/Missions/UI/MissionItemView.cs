using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MissionItemView : MonoBehaviour
{
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private Button claimButton;
    [SerializeField] private GameObject claimedIcon;

    private DailyMission mission;

    public void Setup(DailyMission mission)
    {
        this.mission = mission;

        UpdateUI();
    }

    public void UpdateUI()
    {
        descriptionText.text = GetDescription();
        UpdateProgressText();
        claimButton.interactable = false;

        if (mission.IsCompleted)
        {
            claimButton.interactable = mission.IsCompleted && !mission.RewardTaken;
        }
        if (mission.RewardTaken)
        {
            claimButton.gameObject.SetActive(false);
            claimedIcon.SetActive(true);
        }
    }

    private string GetDescription()
    {
        return mission.Type switch
        {
            DailyMissionTypes.GuessWords => "Отгадать 5 слов",
            DailyMissionTypes.UseHints => "Использовать 5 подсказок",
            _ => ""
        };
    }

    public void OnClaimClicked()
    {
        if (!mission.IsCompleted || mission.RewardTaken) return;

        mission.RewardTaken = true;
        DailyMissionsManager.Instance.ClaimReward(mission);

        UpdateUI();
    }

    public void UpdateProgressText()
    {
        progressText.text = $"{mission.Progress}/{mission.Target}";
    }
}
