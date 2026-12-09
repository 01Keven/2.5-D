using UnityEngine;
using UnityEngine.SceneManagement;

// Menu inicial. Vai no GameObject "MainMenu" da cena MainMenu.
public class MainMenu : MonoBehaviour
{
    [SerializeField] private string firstSceneName = "Cutscene";
    [SerializeField] private GameObject creditsPanel; // opcional

    private void Start()
    {
        Time.timeScale = 1f;
        if (creditsPanel != null) creditsPanel.SetActive(false);
    }

    public void Play()
    {
        SceneManager.LoadScene(firstSceneName);
    }

    public void ShowCredits(bool show)
    {
        if (creditsPanel != null) creditsPanel.SetActive(show);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
