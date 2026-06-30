using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class resetSlots : MonoBehaviour
{
    public GameObject[] slotObjects;
    public GameObject craftedWord;
    public HintWordRevealer hintRevealer;

    public void reset()
    {
        foreach (Transform child in transform)
        {
            child.GetComponent<Button>().interactable = true;
        }


        if (hintRevealer != null)
        {
            hintRevealer.showWord();
        }

    }
}
