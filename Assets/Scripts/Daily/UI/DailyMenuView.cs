using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DailyMenuView : MonoBehaviour
{
    [SerializeField] private MissionItemView missionPrefab;
    [SerializeField] private Transform container;
    [SerializeField] private Dictionary<DailyMission, MissionItemView> uiMap = new();

    //private void OnEnable()
    //{
    //    Build();
    //}

    private void Start()
    {
        EventManager.MissionUpdated += OnMissionUpdated;
        Build();
    }

    private void OnDestroy()
    {
        EventManager.MissionUpdated -= OnMissionUpdated;
    }

    private void Build()
    {
        foreach (Transform child in container)
            Destroy(child.gameObject);

        foreach (var mission in DailyMissionsManager.Instance.Missions)
        {
            var item = Instantiate(missionPrefab, container);
            item.Setup(mission);
            uiMap.Add(mission, item);
        }
    }

    void OnMissionUpdated(DailyMission mission)
    {
        if (uiMap.TryGetValue(mission, out var ui))
        {
            ui.UpdateUI();
        }
    }
}
