using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.UI;

public class Hints : MonoBehaviour
{
    public GameObject[] slotObjects;
    public resetSlots resetSlots;
    public int allowedHintsCount = 5;
    public string openedWord;
    public List<char> charList;
    public GameObject quantity;

    public int hintIndex = 0;
    private HashSet<char> openedLetters = new HashSet<char>();

    void Start()
    {
        // Получаем все объекты с тегом "Slot"
        slotObjects = GameObject.FindGameObjectsWithTag("Slot");
        resetSlots = GetComponent<resetSlots>();

        allowedHintsCount = DataPersistenceManager.instance.gameData.hintCount;
        // Выяснить почему каждый раз вызывается метод Start и из за этого hintIndex получает первоначальное значение из хранилища
        hintIndex = DataPersistenceManager.instance.gameData.hintIndex;
        quantity.GetComponent<TMP_Text>().text = allowedHintsCount.ToString();
    }

    public void openNextLetter(string word)
    {
        allowedHintsCount = DataPersistenceManager.instance.gameData.hintCount;

        if (!canUseHint())
        {
            gameObject.GetComponent<Button>().interactable = false;
            return;
        }
        
        resetSlots = GetComponent<resetSlots>();
        resetSlots.reset();

        hintIndex = DataPersistenceManager.instance.gameData.hintIndex;

        if (hintIndex < MenuGenerator.currentWord.Length)
        {
            resetSlots.craftedWord.GetComponent<TMP_Text>().text = MenuGenerator.currentWord.Substring(0, hintIndex + 1);
            openedLetters.Add(MenuGenerator.currentWord[hintIndex]);
            // Тут даже после завершения уровня hintIndex увеличивается, от чего при открытии всего слова подсказкой след слово с hintIndex
            //var letters = resetSlots.craftedWord.GetComponent<TMP_Text>().text;
            //foreach (char letter in resetSlots.craftedWord.GetComponent<TMP_Text>().text)
            //{
            //    UpdateKeyboard(letter);
            //}

            UpdateKeyboard(MenuGenerator.currentWord[hintIndex]);

            //if (DataPersistenceManager.instance.gameData.hintIndex == 0) {
            //    return;
            //}

            hintIndex++;
            allowedHintsCount--;
            quantity.GetComponent<TMP_Text>().text = allowedHintsCount.ToString();
            DataPersistenceManager.instance.gameData.hintCount = allowedHintsCount;
            DataPersistenceManager.instance.gameData.hintIndex = hintIndex;

            if(DataPersistenceManager.instance.gameData.isLevelDone == true)
            {
                DataPersistenceManager.instance.gameData.hintIndex = 0;
            }

            DailyMissionsManager.Instance.OnHintUsed();


            return;
        }

        hintIndex = 0;
        DataPersistenceManager.instance.gameData.hintIndex = hintIndex;

        return;
    }

    private bool isLevelDone()
    {
        return DataPersistenceManager.instance.gameData.hintIndex == 1;
    }

    public bool canUseHint()
    {
        return allowedHintsCount > 0;
    }

    public string getOpenedWord() {
        return "";
    }

    public string getCurrentRightWord()
    {
        return "current_right_word";
    }

    public void UpdateKeyboard(char openedLetter)
    {

        bool allNull = true;

        foreach (GameObject obj in slotObjects)
        {
            if (obj != null)
            {
                allNull = false;
                break;
            }
        }
        //char openedLetter = MenuGenerator.currentWord[hintIndex];
        if (allNull)
        {
            slotObjects = GameObject.FindGameObjectsWithTag("Slot");
        }

        foreach (GameObject slot in slotObjects)
        {
           
            // Находим дочерний объект word
            Transform wordTransform = slot.transform.Find("Word");
            bool isInteractable = slot.GetComponent<Button>().interactable;

            if (wordTransform.GetComponent<TMP_Text>().text == openedLetter.ToString() && slot.GetComponent<Button>().interactable)
            {
                LetterSetter letterSetter = slot.GetComponent<LetterSetter>();
                letterSetter.CompleteLevel();
                slot.GetComponent<Button>().interactable = false; // Деактивируем кнопку
                break; // Останавливаемся после деактивации первой подходящей кнопки
                //return;
            }
            
        }
    }
}
