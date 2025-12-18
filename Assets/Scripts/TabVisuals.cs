using UnityEngine;
using UnityEngine.UI;

public class TabVisuals : MonoBehaviour
{
    public Image loginTabImage;
    public Image tasksTabImage;

    public Color activeColor = Color.white;
    public Color inactiveColor = Color.gray;

    public void ShowLogin()
    {
        loginTabImage.color = activeColor;
        tasksTabImage.color = inactiveColor;
    }

    public void ShowTasks()
    {
        loginTabImage.color = inactiveColor;
        tasksTabImage.color = activeColor;
    }
}