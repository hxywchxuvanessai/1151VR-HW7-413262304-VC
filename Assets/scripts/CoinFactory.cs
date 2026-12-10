
using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [Header("三種金幣 Prefab")]
    public GameObject goldCoin;
    public GameObject silverCoin;
    public GameObject bronzeCoin;

    [Header("掉落設定")]
    public float interval = 1f;
    public float speed = 3f;
    public float spawnY = 4f;
    public float minX = -5f;
    public float maxX = 5f;

    [Header("產生機率（權重）")]
    public float goldRate = 10f;
    public float silverRate = 30f;
    public float bronzeRate = 60f;

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            timer = 0f;
            SpawnCoin();
        }
    }

    // 由 GameDirector 呼叫，更新難度
    public void SetDifficulty(float newSpeed, float newInterval)
    {
        speed = newSpeed;
        interval = Mathf.Max(0.1f, newInterval);
    }

    void SpawnCoin()
    {
        float totalRate =
            Mathf.Max(0f, goldRate) +
            Mathf.Max(0f, silverRate) +
            Mathf.Max(0f, bronzeRate);

        if (totalRate <= 0f)
            return;

        float random = Random.Range(0f, totalRate);

        GameObject selectedCoin;

        if (random < Mathf.Max(0f, goldRate))
        {
            selectedCoin = goldCoin;
        }
        else if (random <
                 Mathf.Max(0f, goldRate) +
                 Mathf.Max(0f, silverRate))
        {
            selectedCoin = silverCoin;
        }
        else
        {
            selectedCoin = bronzeCoin;
        }

        if (selectedCoin == null)
            return;

        Vector3 spawnPosition = new Vector3(
            Random.Range(minX, maxX),
            spawnY,
            0f
        );

        GameObject newCoin = Instantiate(
            selectedCoin,
            spawnPosition,
            selectedCoin.transform.rotation
        );

        GoldCoinController controller =
            newCoin.GetComponent<GoldCoinController>();

        if (controller != null)
        {
            controller.fallSpeed = speed;
        }
    }

    // 讓已經在畫面中的金幣也一起加速
    public void UpdateExistingCoinSpeed(float newSpeed)
    {
        GoldCoinController[] coins =
            FindObjectsByType<GoldCoinController>(
                FindObjectsSortMode.None
            );

        foreach (GoldCoinController coin in coins)
        {
            coin.fallSpeed = newSpeed;
        }
    }
}
