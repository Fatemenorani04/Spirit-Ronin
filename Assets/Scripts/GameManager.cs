using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    const string HIGH_SCORE_KEY = "HIGH_SCORE";

    [Header("UI (HUD)")]
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text livesText;

    [Header("Win Panel")]
    [SerializeField] WinPanelUI winPanelUI;

    [Header("Game Values")]
    [SerializeField] int startLives = 3;

    [Header("Start Panel")]
    [SerializeField] GameObject startPanel;

    [Header("Spawner")]
    [SerializeField] Spawner spawner;

    public int Score { get; private set; }
    public int Lives { get; private set; }
    public int HighScore { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        HighScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
    }

    void Start()
    {
        ResetGame();
    }

    public void ResetGame()
    {
        Score = 0;
        Lives = startLives;
        RefreshUI();
    }

    public void AddScore(int amount)
    {
        Score += amount;

        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt(HIGH_SCORE_KEY, HighScore);
            PlayerPrefs.Save();
        }

        RefreshUI();
    }

    public void LoseLife(int amount)
    {
        int prevLives = Lives;

        Lives -= amount;
        if (Lives < 0) Lives = 0;

        if (prevLives > Lives && AudioManager.I != null)
            AudioManager.I.PlayLoseLife();

        RefreshUI();

        if (Lives == 0)
            ShowResultPanel();
    }

    public void RefillLives()
    {
        int prevLives = Lives;

        Lives = startLives;

        if (prevLives < startLives && AudioManager.I != null)
            AudioManager.I.PlayRelive();

        RefreshUI();
    }

    public void AddLives(int amount)
    {
        int prevLives = Lives;

        Lives += amount;
        if (Lives < 0) Lives = 0;

        if (prevLives < startLives && Lives >= startLives && AudioManager.I != null)
            AudioManager.I.PlayRelive();

        RefreshUI();
    }

    void RefreshUI()
    {
        if (scoreText)
            scoreText.text = "Score: " + Score;

        if (livesText)
            livesText.text = "Lives: " + Lives;
    }

    void ShowResultPanel()
    {
        if (winPanelUI != null)
        {
            winPanelUI.Show(Score, HighScore);
        }
        else
        {
            Debug.LogWarning("WinPanelUI is not assigned in GameManager!");
        }
    }

    public void StartRun()
    {
        if (AudioManager.I != null)
            AudioManager.I.PlayUIClick();

        if (startPanel != null)
            startPanel.SetActive(false);

        if (spawner != null)
        {
            spawner.RestartFromScratch();
            spawner.enabled = true;
        }
        else
        {
            Debug.LogWarning("Spawner is not assigned in GameManager!");
        }
    }

    public void PlayAgain()
    {
        if (AudioManager.I != null)
            AudioManager.I.PlayUIClick();

        ResetGame();

        if (winPanelUI != null)
            winPanelUI.Hide();

        if (spawner != null)
        {
            spawner.RestartFromScratch();
            spawner.enabled = true;
        }
        else
        {
            Debug.LogWarning("Spawner is not assigned in GameManager!");
        }
    }
}
