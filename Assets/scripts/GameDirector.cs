
using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text moneyText;
    public TMP_Text timerText;
    public TMP_Text levelText;

    // 已經不再自動升級（改成開場選難度），這個欄位保留只是為了不讓場景的參照遺失
    public TMP_Text levelUpText;

    [Header("遊戲時間")]
    public float gameTime = 60f;

    [Header("金幣音效")]
    public AudioSource audioSource;
    public AudioClip coinSound;

    [Header("金幣工廠（留空的話會自動尋找）")]
    public CoinFactory coinFactory;

    private int money = 0;
    private Difficulty difficulty = Difficulty.Easy;
    private float remainingTime;
    private bool started = false;   // 玩家選完難度才會開始
    private bool gameOver = false;

    void Start()
    {
        money = 0;
        started = false;
        gameOver = false;
        remainingTime = gameTime;

        if (levelUpText != null)
            levelUpText.gameObject.SetActive(false);

        // 場景裡沒有手動拖曳 CoinFactory 的話，自動去找
        if (coinFactory == null)
            coinFactory = FindFirstObjectByType<CoinFactory>();

        // 先暫停遊戲（金幣不會掉、時間不會跑），等玩家選完難度再開始
        Time.timeScale = 0f;
        UpdateUI();

        DifficultyMenu.Show(OnDifficultySelected);
    }

    // 玩家在選單按下難度按鈕之後會呼叫這裡
    void OnDifficultySelected(Difficulty selected)
    {
        difficulty = selected;
        ApplyDifficulty();

        started = true;
        Time.timeScale = 1f;
        UpdateUI();

        Debug.Log("選擇難度：" + difficulty);
    }

    void Update()
    {
        if (!started || gameOver)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            gameOver = true;

            UpdateUI();

            Debug.Log("Game Over! Money: $" + money);
            Time.timeScale = 0f;
            return;
        }

        UpdateUI();
    }

    // 依照選的難度設定金幣掉落速度與產生間隔
    void ApplyDifficulty()
    {
        if (coinFactory == null)
            return;

        float newSpeed;
        float newInterval;

        switch (difficulty)
        {
            case Difficulty.Medium:
                newSpeed = 4.5f;
                newInterval = 0.8f;
                break;

            case Difficulty.Hard:
                newSpeed = 6f;
                newInterval = 0.6f;
                break;

            default: // Easy
                newSpeed = 3f;
                newInterval = 1f;
                break;
        }

        coinFactory.SetDifficulty(newSpeed, newInterval);
    }

    public void AddMoney(int amount)
    {
        if (gameOver)
            return;

        money += amount;
        UpdateUI();

        // 播放接金幣音效
        if (audioSource != null && coinSound != null)
        {
            audioSource.PlayOneShot(coinSound);
        }
    }

    void UpdateUI()
    {
        if (moneyText != null)
            moneyText.text = "Money: $" + money;

        if (timerText != null)
            timerText.text =
                "Time: " + Mathf.CeilToInt(remainingTime);

        if (levelText != null)
            levelText.text = "Level: " + (started ? difficulty.ToString() : "-");
    }
}
