using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

// Liga a Timeline ao fluxo do jogo: quando a cutscene termina (ou é pulada), carrega a cena Game.
// Vai no mesmo GameObject do PlayableDirector, na cena Cutscene.
[RequireComponent(typeof(PlayableDirector))]
public class CutsceneController : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "Game";

    private PlayableDirector director;
    private bool loading;

    private void Awake()
    {
        director = GetComponent<PlayableDirector>();
        director.stopped += OnCutsceneStopped; // só dispara se o Wrap Mode = None
    }

    private void Update()
    {
        if (GameInput.SkipDown()) LoadNext();
    }

    private void OnCutsceneStopped(PlayableDirector d)
    {
        LoadNext();
    }

    // Pode ser ligado a um botão "Pular".
    public void LoadNext()
    {
        if (loading) return;
        loading = true;
        SceneManager.LoadScene(nextSceneName);
    }

    private void OnDestroy()
    {
        if (director != null) director.stopped -= OnCutsceneStopped;
    }
}
