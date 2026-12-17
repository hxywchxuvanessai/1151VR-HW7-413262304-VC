
using UnityEngine;

public class GoldCoinController : MonoBehaviour
{
    [Header("金幣設定")]
    public int coinValue = 1000;
    public float fallSpeed = 3f;
    public float destroyY = -5.5f;
    public float catchDistance = 1f;

    // 玩家角色
    private Transform player;

    // 負責更新金額與時間的導演
    private GameDirector director;

    void Start()
    {
        // 尋找警察角色
        GameObject playerObject =
            GameObject.Find("player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogError("找不到 player！");
        }

        // 找到 GameDirector
        director = FindFirstObjectByType<GameDirector>();

        if (director == null)
        {
            Debug.LogError("找不到 GameDirector！");
        }
    }

    void Update()
    {
        // 讓金幣持續往下掉落
        transform.Translate(
            Vector3.down * fallSpeed * Time.deltaTime,
            Space.World
        );

        // 檢查是否碰到玩家
        if (player != null)
        {
            // 頭部的碰撞中心
            Vector3 headPosition =player.position + Vector3.up * 1.2f;

            // 身體的碰撞中心
            Vector3 bodyPosition =player.position + Vector3.up * 0.3f;

            // 計算金幣和頭部、身體的距離
            float headDistance = Vector3.Distance(
                transform.position,
                headPosition
            );

            float bodyDistance = Vector3.Distance(
                transform.position,
                bodyPosition
            );

            // 只要碰到頭部或身體就算接住
            if (headDistance < catchDistance || bodyDistance < catchDistance)
            {
                if (director != null)
                {
                    director.AddMoney(coinValue);
                }

                // 在硬幣旁邊顯示「+分數」（金 1000 / 銀 100 / 銅 10）
                FloatingText.Spawn(
                    "+" + coinValue,
                    transform.position,
                    GetPopupColor()
                );

                Debug.Log("接到金幣！+" + coinValue + " 元");

                Destroy(gameObject);
                return;
            }
        }

        // 金幣掉出畫面就刪除
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    // 依照金額決定「+分數」文字的顏色：金 / 銀 / 銅
    Color GetPopupColor()
    {
        if (coinValue >= 1000)
            return new Color(1f, 0.85f, 0.2f);     // 金色

        if (coinValue >= 100)
            return new Color(0.85f, 0.92f, 1f);    // 銀色

        return new Color(0.95f, 0.55f, 0.25f);     // 銅色
    }
}
