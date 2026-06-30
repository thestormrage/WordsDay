using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    public static bool isLevelDone = false;
    public List<Level> Levels;
    public static int visibleCount = 10;
    private string levelName;
    private bool isCompleted;

    public Level(string levelName, bool isCompleted)
    {
        this.levelName = levelName;
        this.isCompleted = isCompleted;
    }

    public void LevelList()
    {
        Levels = new List<Level>();

        for (int i = 1; i < visibleCount; i++)
        {
            Levels.Add(new Level("Level" + i, false));
        }
    }

   
    public Level GetLevelByNumber(int levelNumber)
    {
        if(Levels[levelNumber] == null)
        {
            Level newLevel = new Level("Level" + levelNumber, false);
            Levels.Add(newLevel);

            return newLevel;
        }

        return Levels[levelNumber];
    }

    public Level GetNextLevel()
    {
        DataPersistenceManager.instance.gameData.currentLevel++;
        // Получаем следующий уровень из списка
        int index = DataPersistenceManager.instance.gameData.currentLevel;
        Level nextLevel = Levels[index];

        // Проверяем, пройден ли уровень
        if (nextLevel.isCompleted)
        {
            // Если пройден, удаляем уровень из списка
            Levels.RemoveAt(index);
        }
        
        // Возвращаем следующий уровень
        return nextLevel;
    }
}
