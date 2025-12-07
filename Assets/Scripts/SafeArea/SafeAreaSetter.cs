using UnityEngine;

/// <summary>
/// јвтоматически подстраивает RectTransform, чтобы он соответствовал Screen.safeArea, 
/// исключа€ области, зан€тые вырезами, индикаторами "домой" и системными панел€ми.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class SafeAreaSetter : MonoBehaviour
{
    private RectTransform rectTransform;
    private Rect currentSafeArea;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (rectTransform == null)
        {
            Debug.LogError("SafeAreaSetter требует компонента RectTransform.");
            enabled = false;
        }

        // «апускаем первичную установку
        ApplySafeArea();
    }

    private void Update()
    {
        // ѕровер€ем, изменилась ли безопасна€ зона (например, при смене ориентации)
        if (Screen.safeArea != currentSafeArea)
        {
            ApplySafeArea();
        }
    }

    private void ApplySafeArea()
    {
        currentSafeArea = Screen.safeArea;

        // ѕолучаем размеры экрана в пиксел€х
        Vector2 screenSize = new Vector2(Screen.width, Screen.height);

        // 1.  онвертируем пиксельные координаты Safe Area в нормализованные (0 до 1)
        Vector2 anchorMin = currentSafeArea.position / screenSize;
        Vector2 anchorMax = (currentSafeArea.position + currentSafeArea.size) / screenSize;

        // 2. ”станавливаем €кор€ (Anchors) RectTransform
        // Ётот шаг гарантирует, что RectTransform будет раст€гиватьс€ на безопасную зону, 
        // независимо от размера экрана.
        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;

        // 3. —брасываем смещени€ (Offsets)
        // ѕоскольку €кор€ уже определ€ют размер, смещени€ должны быть равны нулю, 
        // чтобы RectTransform точно соответствовал Safe Area.
        rectTransform.offsetMin = Vector2.zero; // left, bottom
        rectTransform.offsetMax = Vector2.zero; // right, top (фактически отрицательные значени€)

        // ќтладка
        Debug.Log($"Safe Area обновлена. якор€: Min={anchorMin}, Max={anchorMax}");
    }
}