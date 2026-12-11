using TMPro;
using UnityEngine;
using UnityEngine.UI;

internal static class MenuUiFactory
{
    internal static Image CreateImage(string objectName, Transform parent, Vector2 position,
        Vector2 size, Color color)
    {
        GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer),
            typeof(Image));
        imageObject.transform.SetParent(parent, false);

        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = imageObject.GetComponent<Image>();
        image.color = color;
        return image;
    }

    internal static void SetStretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    internal static void CreateAccent(Transform parent, Vector2 position, Vector2 size, Color color)
    {
        Image accent = CreateImage("Accent", parent, position, size, color);
        accent.raycastTarget = false;
    }

    internal static void CreateSpriteImage(Transform parent, string objectName, Sprite sprite,
        Vector2 position, Vector2 size)
    {
        Image image = CreateImage(objectName, parent, position, size, Color.white);
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;
    }

    internal static TextMeshProUGUI CreateText(Transform parent, string value, float fontSize,
        Vector2 position, Vector2 size, Color color)
    {
        GameObject textObject = new GameObject(value + "Text", typeof(RectTransform), typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.font = TMP_Settings.defaultFontAsset;
        text.text = value;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.fontStyle = FontStyles.Bold;
        text.enableAutoSizing = true;
        text.fontSizeMin = Mathf.Max(14f, fontSize * 0.7f);
        text.fontSizeMax = fontSize;
        text.raycastTarget = false;
        return text;
    }

    internal static Button CreateButton(Transform parent, string label, Vector2 position,
        UnityEngine.Events.UnityAction onClick, bool isPrimary = false)
    {
        Color normalColor = isPrimary
            ? new Color(0.07f, 0.2f, 0.34f, 0.98f)
            : new Color(0.035f, 0.06f, 0.14f, 0.94f);
        Image image = CreateImage(label + "Button", parent, position, new Vector2(430f, 72f), normalColor);
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = new ColorBlock
        {
            normalColor = normalColor,
            highlightedColor = new Color(0.1f, 0.36f, 0.58f, 1f),
            pressedColor = new Color(0.35f, 0.8f, 0.96f, 1f),
            selectedColor = new Color(0.09f, 0.28f, 0.46f, 1f),
            disabledColor = new Color(0.25f, 0.3f, 0.36f, 0.5f),
            colorMultiplier = 1f,
            fadeDuration = 0.14f
        };
        button.gameObject.AddComponent<Outline>().effectColor =
            new Color(0.35f, 0.76f, 1f, isPrimary ? 0.8f : 0.38f);
        CreateAccent(button.transform, new Vector2(-190f, 0f), new Vector2(4f, 28f),
            new Color(0.35f, 0.82f, 1f, isPrimary ? 0.95f : 0.58f));
        button.onClick.AddListener(onClick);
        button.gameObject.AddComponent<MenuButtonHover>();

        TextMeshProUGUI text = CreateText(button.transform, label, 26f, Vector2.zero,
            new Vector2(410f, 64f), isPrimary ? Color.white : new Color(0.87f, 0.9f, 1f, 1f));
        text.raycastTarget = false;
        return button;
    }
}
