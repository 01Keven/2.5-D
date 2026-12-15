using System;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Regras da run")]
    [SerializeField] private int targetScore = 100;      
    [SerializeField] private float timeLimit = 60f;    
    [SerializeField] private string menuSceneName = "MainMenu";

    [SerializeField] private bool endlessMode = true;         
    [SerializeField] private float timeBonusPerDelivery = 8f;  
    [SerializeField] private float maxTime = 90f;             

    private const string BestScoreKey = "BestScore";

    public int Score { get; private set; }
    public int BestScore { get; private set; }
    public int TargetScore => targetScore;
    public bool IsEndless => endlessMode;
    public float TimeBonus => timeBonusPerDelivery;
    public float TimeRemaining { get; private set; }
    public bool IsPlaying { get; private set; }

    public event Action<int> OnScoreChanged;
    public event Action<float> OnTimeChanged;
    public event Action OnWin;
    public event Action OnLose;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        Score = 0;
        BestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
        TimeRemaining = timeLimit;
        IsPlaying = true;
    }

    private void Update()
    {
        if (!IsPlaying) return;

        TimeRemaining = Mathf.Max(0f, TimeRemaining - Time.deltaTime);
        OnTimeChanged?.Invoke(TimeRemaining);

        if (TimeRemaining <= 0f) Lose();
    }

    public void AddScore(int amount)
    {
        if (!IsPlaying) return;

        Score = Mathf.Max(0, Score + amount);
        OnScoreChanged?.Invoke(Score);

        if (!endlessMode && Score >= targetScore) Win();
    }

    public void AddTime(float seconds)
    {
        if (!IsPlaying) return;

        TimeRemaining += seconds;
        if (maxTime > 0f) TimeRemaining = Mathf.Min(TimeRemaining, maxTime);
        TimeRemaining = Mathf.Max(0f, TimeRemaining);
        OnTimeChanged?.Invoke(TimeRemaining);
    }

    public void RegisterDelivery(int points)
    {
        AddScore(points);
        AddTime(timeBonusPerDelivery);
    }

    private void Win()
    {
        SaveBest();
        IsPlaying = false;
        Time.timeScale = 0f;
        OnWin?.Invoke();
    }

    private void Lose()
    {
        SaveBest();
        IsPlaying = false;
        Time.timeScale = 0f;
        OnLose?.Invoke();
    }

    private void SaveBest()
    {
        if (Score > BestScore)
        {
            BestScore = Score;
            PlayerPrefs.SetInt(BestScoreKey, BestScore);
            PlayerPrefs.Save();
        }
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}