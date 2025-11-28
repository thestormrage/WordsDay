using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirebaseLoaderManager : MonoBehaviour
{
    public GameObject loaderUI;

    public void ShowLoader()
    {
        if (loaderUI != null)
        {
            loaderUI.SetActive(true);
        }
    }

    public void HideLoader()
    {
        if (loaderUI != null)
        {
            loaderUI.SetActive(false);
        }
    }
}
