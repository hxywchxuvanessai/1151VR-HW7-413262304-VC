using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using TMPro;

// 遊戲難度：簡單 / 中等 / 困難
public enum Difficulty
{
    Easy,
    Medium,
    Hard
}

// 遊戲開始時顯示的難度選擇畫面
// 整個畫面都是用程式產生的，不需要在 Unity 裡手動建立 UI
public static class DifficultyMenu
{
    // 顯示選單；玩家按下按鈕後，選單會消失並呼叫 onSelected
    public static void Show(System.Action<Difficulty> onSelected)
    {
        EnsureEventSystem();

        // 建立 Canvas
        GameObject canvasObject = new GameObject(
            "DifficultyMenuCanvas",
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // 半透明黑色背景（蓋住遊戲畫面）
        GameObject background = CreateUIObject("Background", canvasObject.transform, typeof(Image));
        background.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.75f);
        RectTransform bgRect = background.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        // 標題
        CreateLabel(
            canvasObject.transform,
            "Title",
            "SELECT DIFFICULTY",
            90f,
            new Vector2(0f, 310f),
            new Vector2(1400f, 150f)
        );

        // 三個難度按鈕
        CreateButton(canvasObject, "EASY", new Color(0.30f, 0.69f, 0.31f),
            new Vector2(0f, 100f), Difficulty.Easy, onSelected);

        CreateButton(canvasObject, "MEDIUM", new Color(1.00f, 0.65f, 0.15f),
            new Vector2(0f, -60f), Difficulty.Medium, onSelected);

        CreateButton(canvasObject, "HARD", new Color(0.90f, 0.25f, 0.25f),
            new Vector2(0f, -220f), Difficulty.Hard, onSelected);
    }

    static void CreateButton(
        GameObject canvasObject,
        string label,
        Color color,
        Vector2 position,
        Difficulty difficulty,
        System.Action<Difficulty> onSelected)
    {
        GameObject buttonObject = CreateUIObject(
            label + "Button",
            canvasObject.transform,
            typeof(Image),
            typeof(Button)
        );

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(520f, 130f);

        Image image = buttonObject.GetComponent<Image>();
        image.color = color;

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;

        // 滑鼠移上去變暗一點、按下去再暗一點
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        colors.pressedColor = new Color(0.65f, 0.65f, 0.65f, 1f);
        button.colors = colors;

        button.onClick.AddListener(() =>
        {
            Object.Destroy(canvasObject);   // 關掉選單
            onSelected(difficulty);         // 通知 GameDirector
        });

        CreateLabel(buttonObject.transform, "Label", label, 70f, Vector2.zero, rect.sizeDelta);
    }

    static void CreateLabel(
        Transform parent,
        string objectName,
        string text,
        float fontSize,
        Vector2 position,
        Vector2 size)
    {
        GameObject labelObject = CreateUIObject(objectName, parent, typeof(TextMeshProUGUI));

        RectTransform rect = labelObject.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        TextMeshProUGUI tmp = labelObject.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
    }

    // 建立一個置中錨點的 UI 物件
    static GameObject CreateUIObject(string objectName, Transform parent, params System.Type[] components)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        foreach (System.Type component in components)
            go.AddComponent(component);

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        return go;
    }

    // 場景裡沒有 EventSystem 的話，按鈕不會有反應，所以自動補一個
    static void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null)
            return;

        new GameObject(
            "EventSystem",
            typeof(EventSystem),
            typeof(InputSystemUIInputModule)
        );
    }
}
