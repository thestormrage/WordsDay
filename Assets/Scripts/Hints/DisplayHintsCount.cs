using TMPro;
using UnityEngine;
using static UnityEditor.Timeline.TimelinePlaybackControls;

[RequireComponent(typeof(TextMeshProUGUI))]
public class DisplayHintsCount : MonoBehaviour
{
    private TextMeshProUGUI hintsCountText;

    private void Awake()
    {
        // Нам даже не нужно перетаскивать ссылку вручную! 
        // Скрипт сам возьмет текстовый компонент с того объекта, на котором висит.
        hintsCountText = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        // Подписываемся на глобальное событие при активации объекта
        EventManager.HintsChanged += UpdateHintsCountText;

        // Сразу запрашиваем актуальное значение при включении панели, 
        // чтобы текст не оставался дефолтным (например, "New Text")
        if (DataPersistenceManager.instance != null && DataPersistenceManager.instance.gameData != null)
        {
            UpdateHintsCountText(DataPersistenceManager.instance.gameData.hintCount);
        }
    }

    private void OnDisable()
    {
        // Обязательно отписываемся, чтобы не было утечек памяти
        EventManager.HintsChanged -= UpdateHintsCountText;
    }

    private void UpdateHintsCountText(int newCount)
    {
        hintsCountText.text = newCount.ToString();
    }
}
