using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HintButtonHandler: MonoBehaviour
{
    public Hints hints;
    public HintPopup popup;

    public void TryUseHint()
    {
        if (DataPersistenceManager.instance.gameData.hintCount > 0)
        {
            hints.openNextLetter(""); // применить подсказку ѕочем после этого вызова идет дальше ShowPopup?
        }
        else
        {
            popup.ShowPopup(); // открыть попап
        }
    }
}
