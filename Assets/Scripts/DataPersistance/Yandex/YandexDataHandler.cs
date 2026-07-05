using System;
using System.Threading.Tasks;
using YG;

public class YandexDataHandler : IDataHandler
{
    public GameData Load()
    {
        if (YG2.saves.gameData == null)
        {
            YG2.saves.gameData = new GameData();
        }

        return YG2.saves.gameData;
    }

    public void Save(GameData data)
    {
        YG2.saves.gameData = data;
        YG2.SaveProgress();
    }

    public void LoadAsync(Action<GameData> onComplete)
    {
        GameData data = Load();
        onComplete?.Invoke(data);
    }

    public async Task<GameData> LoadUserDataAsync()
    {
        GameData data = Load();
        
        EventManager.OnDataLoaded(); 

        return data;
    }

    public async Task SaveAsync(GameData gameData)
    {
        Save(gameData);
    }
}