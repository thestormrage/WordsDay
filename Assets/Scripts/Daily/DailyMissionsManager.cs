using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DailyMissionTypes;

public class DailyMissionsManager : MonoBehaviour
{
    public static DailyMissionsManager Instance { get; private set; }

    public List<DailyMission> Missions = new List<DailyMission>();

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        GenerateDailyMissions();
    }

    //private void Start()
    //{
    //    GenerateDailyMissions();
    //}

    private void GenerateDailyMissions()
    {
        Missions.Clear();

        Missions.Add(new DailyMission
        {
            Type = DailyMissionTypes.GuessWords,
            Target = 5
        });

        Missions.Add(new DailyMission
        {
            Type = DailyMissionTypes.UseHints,
            Target = 5
        });
    }

    // ---- события из игры ----

    public void OnWordGuessed()
    {
        AddProgress(DailyMissionTypes.GuessWords);
    }

    public void OnHintUsed()
    {
        AddProgress(DailyMissionTypes.UseHints);
    }

    private void AddProgress(DailyMissionTypes type)
    {
        foreach (var mission in Missions)
        {
            if (mission.Type == type)
            {
                mission.AddProgress();
            }
        }
    }
}
