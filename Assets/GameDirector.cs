using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public GameObject gameOverText;

    public float timeLimit = 120f;
    public MonoBehaviour[] generators;
    public float[] switchTimes = { 90f, 60f, 30f };

    int score = 0;
    int currentStage = -1;
    float timeLeft;

    public bool IsGameOver { get; private set; }

    void Start()
    {
        timeLeft = timeLimit;
        IsGameOver = false;
        if (gameOverText != null) gameOverText.SetActive(false);
        SetStage(0);
        UpdateUI();
    }

    void Update()
    {
        if (IsGameOver) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            GameOver();
        }

        int stage = 0;
        foreach (float t in switchTimes)
        {
            if (timeLeft <= t) stage++;
        }
        if (stage != currentStage) SetStage(stage);

        UpdateUI();
    }

    public void AddScore(int amount)
    {
        if (IsGameOver) return;
        score += amount;
        UpdateUI();
    }

    void SetStage(int stage)
    {
        if (IsGameOver) return;
        currentStage = stage;
        for (int i = 0; i < generators.Length; i++)
        {
            if (generators[i] != null) generators[i].enabled = (i == stage);
        }
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (timerText != null) timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);
    }

    void GameOver()
    {
        IsGameOver = true;
        if (gameOverText != null) gameOverText.SetActive(true);

        foreach (MonoBehaviour g in generators)
        {
            if (g != null) g.enabled = false;
        }

        foreach (ItemDrop drop in FindObjectsByType<ItemDrop>(FindObjectsSortMode.None))
        {
            drop.enabled = false;
        }
    }
}