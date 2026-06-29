using System;
using System.Threading.Tasks;

public interface IDataHandler
{

    void LoadAsync(Action<GameData> onComplete);
    void Save(GameData data);
    Task<GameData> LoadUserDataAsync();
    Task SaveAsync(GameData gameData);
}
