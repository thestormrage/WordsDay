using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameData
{
    public int currentLevel;
    public int coins;
    public string currentWord;
    public bool isLevelDone;
    public int hintIndex;
    public int hintCount;


    public GameData()
    {
        currentLevel = 1;
        coins = 0;
        currentWord = "";
        isLevelDone = true;
        hintIndex = 0;
        hintCount = 5;
    }

}