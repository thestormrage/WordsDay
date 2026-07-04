using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using static DailyMissionTypes;

public class DailyMissionsManager : MonoBehaviour, IDataPersistence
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

    public void LoadData(GameData data)
    {
        string today = System.DateTime.UtcNow.ToString("yyyy-MM-dd");

        // ƒобавили проверку на data.dailyMissions.Count == 0
        if (data.dailyMissions == null || data.dailyMissions.Count == 0 || data.dailyMissionsDate != today)
        {
            GenerateDailyMissions();

            // ќЅя«ј“≈Ћ№Ќќ синхронизируем локальные миссии с глобальным сохранением, 
            // чтобы UI и другие скрипты видели их сразу
            data.dailyMissions = Missions;
            data.dailyMissionsDate = today;
        }
        else
        {
            Missions = data.dailyMissions;
        }
    }

    public void SaveData(GameData data)
    {
        data.dailyMissions = Missions;
    }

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

    // ---- событи€ из игры ----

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
                EventManager.OnMissionUpdated(mission);
            }
        }
    }

    public void ClaimReward(DailyMission mission)
    {
        DataPersistenceManager.instance.gameData.coins += mission.RewardCoins;
        EventManager.OnCoinCollected();
    }
}
