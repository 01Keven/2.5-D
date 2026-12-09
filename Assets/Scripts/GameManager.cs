using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Controla as regras da run: pontos, tempo, vitória e derrota.
// Vai no GameObject "GameManager" da cena Game.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Regras da run")]
    [SerializeField] private int targetScore = 100;      // pontos para vencer
    [SerializeField] private float timeLimit = 120f;     // segundos da run
    [SerializeField] private string menuSceneName = "MainMenu";

    public int Score { get; private set; }
    public int TargetScore => targetScore;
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

    // Use valores negativos para tirar pontos.
    public void AddScore(int amount)
    {
        if (!IsPlaying) return;

        Score = Mathf.Max(0, Score + amount);
        OnScoreChanged?.Invoke(Score);

        if (Score >= targetScore) Win();
    }

    private void Win()
    {
        IsPlaying = false;
        Time.timeScale = 0f;
        OnWin?.Invoke();
    }

    private void Lose()
    {
        IsPlaying = false;
        Time.timeScale = 0f;
        OnLose?.Invoke();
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
