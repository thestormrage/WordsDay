using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class DisplayHintsCount : MonoBehaviour
{
    private TextMeshProUGUI hintsCountText;

    private void Awake()
    {
        hintsCountText = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        EventManager.HintsChanged += UpdateHintsCountText;

        if (DataPersistenceManager.instance != null && DataPersistenceManager.instance.gameData != null)
        {
            UpdateHintsCountText(DataPersistenceManager.instance.gameData.hintCount);
        }
    }

    private void OnDisable()
    {
        EventManager.HintsChanged -= UpdateHintsCountText;
    }

    private void UpdateHintsCountText(int newCount)
    {
        hintsCountText.text = newCount.ToString();
    }
}
