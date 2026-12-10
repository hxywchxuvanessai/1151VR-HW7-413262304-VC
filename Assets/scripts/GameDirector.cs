
using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text moneyText;
    public TMP_Text timerText;
    public TMP_Text levelText;
    public TMP_Text levelUpText;

    [Header("遊戲時間")]
    public float gameTime = 60f;

    [Header("金幣音效")]
    public AudioSource audioSource;
    public AudioClip coinSound;

    [Header("金幣工廠")]
    public CoinFactory coinFactory;

    private int money = 0;
    private int level = 1;
    private float remainingTime;
    private float levelUpTimer = 0f;
    private bool gameOver = false;

    void Start()
    {
        Time.timeScale = 1f;

        money = 0;
        level = 1;
        gameOver = false;
        remainingTime = gameTime;

        if (levelUpText != null)
            levelUpText.gameObject.SetActive(false);

        SetLevelDifficulty();
        UpdateUI();
    }

    void Update()
    {
        if (gameOver)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            gameOver = true;

            if (levelUpText != null)
                levelUpText.gameObject.SetActive(false);

            UpdateUI();

            Debug.Log("Game Over! Money: $" + money);
            Time.timeScale = 0f;
            return;
        }

        // 每經過 20 秒提升一個等級
        int newLevel = 1;

        if (gameTime - remainingTime >= 40f)
            newLevel = 3;
        else if (gameTime - remainingTime >= 20f)
            newLevel = 2;

        if (newLevel != level)
        {
            level = newLevel;
            LevelUp();
        }

        // Level Up 顯示 1.5 秒
        if (levelUpTimer > 0f)
        {
            levelUpTimer -= Time.deltaTime;

            if (levelUpTimer <= 0f && levelUpText != null)
            {
                levelUpText.gameObject.SetActive(false);
            }
        }

        UpdateUI();
    }

    void LevelUp()
    {
        SetLevelDifficulty();

        if (levelUpText != null)
        {
            levelUpText.text = "LEVEL UP!";
            levelUpText.gameObject.SetActive(true);
            levelUpTimer = 1.5f;
        }

        Debug.Log("Level Up! Level " + level);
    }

    void SetLevelDifficulty()
    {
        if (coinFactory == null)
            return;

        float newSpeed = 3f;
        float newInterval = 1f;

        if (level == 2)
        {
            newSpeed = 4.5f;
            newInterval = 0.8f;
        }
        else if (level == 3)
        {
            newSpeed = 6f;
            newInterval = 0.6f;
        }

        coinFactory.SetDifficulty(newSpeed, newInterval);
        coinFactory.UpdateExistingCoinSpeed(newSpeed);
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
            levelText.text = "Level: " + level;
    }
}
