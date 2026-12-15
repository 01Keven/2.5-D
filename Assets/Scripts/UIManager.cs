using System.Collections;
using TMPro;
using UnityEngine;

// HUD, slots do inventário e painéis de pausa / vitória / derrota.
// Vai no GameObject "UIManager" (ou no Canvas) da cena Game.
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private TextMeshProUGUI promptText;

    [Header("Inventário")]
    [SerializeField] private InventorySlotUI[] slots;

    [Header("Painéis")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] public GameObject menuPanel;

    [Header("Comeaçar")]
    [SerializeField] public bool jogoInicio = false;

    [Header("Fim de jogo (opcional)")]
    [Tooltip("Texto dentro do LosePanel que mostra os pontos e o recorde.")]
    [SerializeField] private TextMeshProUGUI finalScoreText;

    private Coroutine messageRoutine;
    private bool isPaused;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 0f;
        if (menuPanel != null) menuPanel.SetActive(true);
    }

    private void Start()
    {
        if (jogoInicio) return;
        jogoInicio = true;
        menuPanel.SetActive(false);
        Time.timeScale = 1f;

        GameManager gm = GameManager.Instance;
        gm.OnScoreChanged += UpdateScore;
        gm.OnTimeChanged += UpdateTimer;
        gm.OnWin += ShowWin;
        gm.OnLose += ShowLose;

        InventorySystem.Instance.OnChanged += RefreshInventory;

        UpdateScore(gm.Score);
        UpdateTimer(gm.TimeRemaining);
        RefreshInventory();

        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (messageText != null) messageText.text = "";
        HidePrompt();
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

    // ---------- HUD ----------
    private void UpdateScore(int score)
    {
        if (scoreText == null) return;

        GameManager gm = GameManager.Instance;
        // Modo infinito: só mostra os pontos. Com meta: "Pontos: 25 / 100".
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

    // ---------- Inventário ----------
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

    // ---------- Painéis ----------

    private void ShowMenu()
    {
        if (menuPanel != null) menuPanel.SetActive(true);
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

    // ---------- Botões (ligar no OnClick) ----------
    public void OnResumeClicked() { if (isPaused) TogglePause(); }
    public void OnRestartClicked() { GameManager.Instance.Restart(); }
    public void OnMenuClicked() { GameManager.Instance.GoToMenu(); }
}