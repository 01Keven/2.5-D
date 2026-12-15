using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;


public class CutsceneController : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "Game";

    private VideoPlayer video;
    private bool loading;

    private void Awake()
    {
        Time.timeScale = 1f;

        video = GetComponent<VideoPlayer>();
        video.playOnAwake = false;
        video.isLooping = false;
        video.loopPointReached += OnVideoFinished; // dispara quando o vídeo chega ao fim
        video.errorReceived += OnVideoError;
    }

    private void Start()
    {
        video.Play();
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        LoadNext();
    }

    // Se o vídeo falhar, não deixa o jogador preso numa tela preta.
    private void OnVideoError(VideoPlayer vp, string message)
    {
        Debug.LogError("Erro no vídeo da cutscene: " + message);
        LoadNext();
    }

    private void LoadNext()
    {
        if (loading) return;
        loading = true;
        SceneManager.LoadScene(nextSceneName);
    }

    private void OnDestroy()
    {
        if (video == null) return;
        video.loopPointReached -= OnVideoFinished;
        video.errorReceived -= OnVideoError;
    }
}