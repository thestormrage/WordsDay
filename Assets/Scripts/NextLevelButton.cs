using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NextLevelButton : MonoBehaviour
{
    public GameObject resetButton;
    public InterstitialAdsManager adsManager;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnNextLevelClicked);
    }

    private void Update()
    {
        if(Level.isLevelDone)
        {
            Button button = GetComponent<Button>();
            button.interactable = true;

            resetButton.GetComponent<Button>().interactable = false;
            Level.isLevelDone = false;
        }  
    }

    private void OnNextLevelClicked()
    {
        if (adsManager != null)
        {
            adsManager.TryShowAdAfterLevel();
        }
    }
}
