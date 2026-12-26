using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Builds the UI in code so the project needs no prefabs.
public static class UIBuilder
{
    static Font Font => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    public static Canvas CreateCanvas()
    {
        var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        if (Object.FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        return canvas;
    }

    public static RectTransform Rect(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var go = new GameObject("Element", typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    public static RectTransform Fill(Transform parent)
    {
        var rt = Rect(parent, Vector2.zero, Vector2.zero, Vector2.zero);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;
        return rt;
    }

    public static RectTransform Panel(Transform parent, Color color)
    {
        var rt = Fill(parent);
        rt.gameObject.AddComponent<Image>().color = color;
        return rt;
    }

    public static Text Label(Transform parent, string content, int size, Vector2 anchor, Vector2 pos, Vector2 sz)
    {
        var rt = Rect(parent, anchor, pos, sz);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = Font;
        t.fontSize = Mathf.RoundToInt(size * Settings.TextScale);
        t.text = content;
        t.color = Color.white;
        t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    // A full-screen rect inside the phone's safe area, so the in-match buttons stay clear of notches and rounded corners.
    public static RectTransform SafeFill(Transform parent)
    {
        UnityEngine.Rect safe = Screen.safeArea;
        var rt = Rect(parent, Vector2.zero, Vector2.zero, Vector2.zero);
        rt.anchorMin = new Vector2(safe.xMin / Screen.width, safe.yMin / Screen.height);
        rt.anchorMax = new Vector2(safe.xMax / Screen.width, safe.yMax / Screen.height);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
        return rt;
    }

    // A button that reports press and release (for steering and tapping).
    public static RectTransform ActionButton(Transform parent, string label, Vector2 anchor, Vector2 pos, Vector2 sz,
        System.Action down = null, System.Action up = null)
    {
        var rt = Rect(parent, anchor, pos, sz);
        rt.gameObject.AddComponent<Image>().color = new Color(0.15f, 0.4f, 0.9f, 0.85f);
        var hb = rt.gameObject.AddComponent<HoldButton>();
        hb.Pressed = down;
        hb.Released = up;
        Label(rt, label, 42, new Vector2(0.5f, 0.5f), Vector2.zero, sz);
        return rt;
    }

    // A standard clickable menu button.
    public static Button MenuButton(Transform parent, string label, Vector2 pos, Vector2 sz, System.Action onClick)
    {
        var rt = Rect(parent, new Vector2(0.5f, 0.5f), pos, sz);
        rt.gameObject.AddComponent<Image>().color = new Color(0.9f, 0.55f, 0.1f);
        var button = rt.gameObject.AddComponent<Button>();
        button.onClick.AddListener(() => onClick());
        Label(rt, label, 52, new Vector2(0.5f, 0.5f), Vector2.zero, sz);
        return button;
    }
}
