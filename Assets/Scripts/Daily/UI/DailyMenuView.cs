using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DailyMenuView : MonoBehaviour
{
    [SerializeField] private MissionItemView missionPrefab;
    [SerializeField] private Transform container;

    //private void OnEnable()
    //{
    //    Build();
    //}

    private void Start()
    {
        Build();
    }

    private void Build()
    {
        foreach (Transform child in container)
            Destroy(child.gameObject);

        foreach (var mission in DailyMissionsManager.Instance.Missions)
        {
            var item = Instantiate(missionPrefab, container);
            item.Setup(mission);
        }
    }
}
