using System.Collections;
using TMPro;
using UnityEngine;


public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private TextMeshProUGUI promptText;

    [SerializeField] private InventorySlotUI[] slots;

    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] public GameObject menuPanel; // opcional: é escondido ao iniciar a partida

    [SerializeField] private TextMeshProUGUI finalScoreText;

    private Coroutine messageRoutine;
    private bool isPaused;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        
        GameManager gm = GameManager.Instance;
        gm.OnScoreChanged += UpdateScore;
        gm.OnTimeChanged += UpdateTimer;
        gm.OnWin += ShowWin;
        gm.OnLose += ShowLose;

        InventorySystem.Instance.OnChanged += RefreshInventory;

        UpdateScore(gm.Score);
        UpdateTimer(gm.TimeRemaining);
        RefreshInventory();

        if (menuPanel != null) menuPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (messageText != null) messageText.text = "";
        HidePrompt();

        Time.timeScale = 1f;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged -= UpdateScore;
            GameManager.Instance.OnTimeChanged -= UpdateTimer;
            GameManager.Instance.OnWin -= ShowWin;
            GameManager.Instance.OnLose -= ShowLose;
        }
        if (InventorySystem.Instance != null)
            InventorySystem.Instance.OnChanged -= RefreshInventory;
    }

    private void Update()
    {
        if (GameInput.PauseDown()) TogglePause();
    }

    private void UpdateScore(int score)
    {
        if (scoreText == null) return;

        GameManager gm = GameManager.Instance;
        scoreText.text = gm.IsEndless
            ? "Pontos: " + score
            : "Pontos: " + score + " / " + gm.TargetScore;
    }

    private void UpdateTimer(float time)
    {
        if (timerText == null) return;
        int total = Mathf.CeilToInt(time);
        timerText.text = (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }

    public void ShowMessage(string text, float duration = 2f)
    {
        if (messageText == null) return;
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = StartCoroutine(MessageRoutine(text, duration));
    }

    private IEnumerator MessageRoutine(string text, float duration)
    {
        messageText.text = text;
        yield return new WaitForSecondsRealtime(duration);
        messageText.text = "";
    }

    public void ShowPrompt(string text)
    {
        if (promptText == null) return;
        promptText.text = text;
        promptText.gameObject.SetActive(true);
    }

    public void HidePrompt()
    {
        if (promptText != null) promptText.gameObject.SetActive(false);
    }

    private void RefreshInventory()
    {
        InventorySystem inv = InventorySystem.Instance;
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].gameObject.SetActive(i < inv.MaxSlots);
            if (i < inv.Letters.Count) slots[i].SetItem(inv.Letters[i]);
            else slots[i].SetEmpty();
        }
    }

    private void ShowWin()
    {
        UpdateFinalScore();
        if (winPanel != null) winPanel.SetActive(true);
    }

    private void ShowLose()
    {
        UpdateFinalScore();
        if (losePanel != null) losePanel.SetActive(true);
    }

    private void UpdateFinalScore()
    {
        if (finalScoreText == null) return;
        GameManager gm = GameManager.Instance;
        finalScoreText.text = "Pontos: " + gm.Score + "\nRecorde: " + gm.BestScore;
    }

    private void TogglePause()
    {
        if (!GameManager.Instance.IsPlaying && !isPaused) return; // já acabou o jogo
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        if (pausePanel != null) pausePanel.SetActive(isPaused);
    }

    public void OnResumeClicked() { if (isPaused) TogglePause(); }
    public void OnRestartClicked() { GameManager.Instance.Restart(); }
    public void OnMenuClicked() { GameManager.Instance.GoToMenu(); }
}