using UnityEngine;
using TMPro;

// 吃到硬幣時，在硬幣旁邊顯示「+分數」，會往上飄並慢慢淡出
// 這個物件是用程式在執行時產生的，不需要在 Unity 裡額外設定 Prefab
public class FloatingText : MonoBehaviour
{
    public float duration = 1f;     // 總共顯示幾秒
    public float riseSpeed = 1.5f;  // 往上飄的速度

    private TextMeshPro tmp;
    private Color baseColor;
    private float elapsed = 0f;

    // 在 coinPosition 旁邊產生一個浮動文字
    public static void Spawn(string message, Vector3 coinPosition, Color color, float fontSize = 7f)
    {
        GameObject go = new GameObject("FloatingText");

        // 放在硬幣的右上方（旁邊）
        Vector3 position = coinPosition + new Vector3(0.8f, 0.4f, 0f);

        // 往相機方向挪一點，避免被警察模型擋住；並讓文字面向相機
        Camera cam = Camera.main;
        if (cam != null)
        {
            float distance = Vector3.Dot(position - cam.transform.position, cam.transform.forward);
            position -= cam.transform.forward * Mathf.Clamp(distance * 0.5f, 0f, 3f);
            go.transform.rotation = cam.transform.rotation;
        }

        go.transform.position = position;

        FloatingText floating = go.AddComponent<FloatingText>();
        floating.Setup(message, color, fontSize);
    }

    void Setup(string message, Color color, float fontSize)
    {
        baseColor = color;

        tmp = gameObject.AddComponent<TextMeshPro>();
        tmp.rectTransform.sizeDelta = new Vector2(10f, 3f);
        tmp.text = message;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = color;

        // 黑色外框，讓文字在任何背景上都看得清楚
        tmp.outlineWidth = 0.25f;
        tmp.outlineColor = Color.black;

        // 確保顯示在其他物件的前面
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer != null)
            meshRenderer.sortingOrder = 100;
    }

    void Update()
    {
        // 用 unscaledDeltaTime：就算遊戲結束 (timeScale = 0) 文字也會正常淡出
        elapsed += Time.unscaledDeltaTime;
        float t = elapsed / duration;

        if (t >= 1f)
        {
            Destroy(gameObject);
            return;
        }

        // 往上飄
        transform.position += Vector3.up * riseSpeed * Time.unscaledDeltaTime;

        // 前半段保持不透明，後半段淡出
        Color c = baseColor;
        c.a = 1f - Mathf.InverseLerp(0.5f, 1f, t);
        tmp.color = c;

        // 剛出現時有一點「彈出」的縮放效果
        float scale = Mathf.Lerp(0.6f, 1f, Mathf.Clamp01(t * 6f));
        transform.localScale = Vector3.one * scale;
    }
}
