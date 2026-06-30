using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HintWordRevealer : MonoBehaviour
{
    public GameObject craftedWord;
    public GameObject openNextLetterHintButton;
    public GameObject keyboard;

    public void cleanCraftedWord()
    {
        craftedWord.transform.GetChild(1).GetComponent<TMP_Text>().text = "";
    }

    public bool isNeedToUpdateKeyboard()
    {
        return DataPersistenceManager.instance.gameData.hintIndex > 0;
    }

    public void updateKeyboard(char letter) {
        foreach (Transform key in keyboard.transform)
        {
            TMP_Text keyText = key.GetComponentInChildren<TMP_Text>();
            Button btn = key.GetComponent<Button>();

            if (keyText.text == letter.ToString() && btn.interactable)
            {
                btn.interactable = false; // Деактивируем кнопку
                break;
            }
        }
    }

    public void showCraftedWordFromHintIndex()
    {
        craftedWord.transform.GetChild(1).GetComponent<TMP_Text>().text = MenuGenerator.currentWord.Substring(0, DataPersistenceManager.instance.gameData.hintIndex);
    }

    public void showWord()
    {
        cleanCraftedWord();
        if (isNeedToUpdateKeyboard())
        {
            showCraftedWordFromHintIndex();

            var letters = MenuGenerator.currentWord.Substring(0, DataPersistenceManager.instance.gameData.hintIndex);

            foreach (char letter in letters)
            {
                updateKeyboard(letter);
            }

        }
    }
}
