using UnityEngine;

// NOVO. Animação de sprites (idle e correr) sem precisar do Animator.
// Vai no filho "Visual" do carteiro e do cachorro (o objeto que tem o SpriteRenderer).
// O PlayerController e o DogEnemy ligam e desligam a corrida sozinhos.
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteAnimator : MonoBehaviour
{
    [Header("Frames")]
    [Tooltip("Parado. Pode ter só 1 sprite. Se ficar vazio, usa o primeiro frame de corrida.")]
    [SerializeField] private Sprite[] idleFrames;
    [Tooltip("Correndo. Arraste os frames na ordem da animação.")]
    [SerializeField] private Sprite[] runFrames;

    [Header("Velocidade")]
    [SerializeField] private float idleFps = 4f;
    [SerializeField] private float runFps = 10f;

    private SpriteRenderer sr;
    private bool isMoving;
    private float timer;
    private int frame;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        ApplyFrame();
    }

    // Chamado pelo PlayerController / DogEnemy.
    public void SetMoving(bool moving)
    {
        if (moving == isMoving) return;
        isMoving = moving;
        timer = 0f;
        frame = 0;
        ApplyFrame();
    }

    private void Update()
    {
        Sprite[] frames = CurrentFrames();
        if (frames == null || frames.Length <= 1) return;

        float fps = isMoving ? runFps : idleFps;
        if (fps <= 0f) return;

        timer += Time.deltaTime;
        float step = 1f / fps;
        while (timer >= step)
        {
            timer -= step;
            frame = (frame + 1) % frames.Length;
            ApplyFrame();
        }
    }

    private Sprite[] CurrentFrames()
    {
        if (isMoving) return (runFrames != null && runFrames.Length > 0) ? runFrames : idleFrames;
        if (idleFrames != null && idleFrames.Length > 0) return idleFrames;
        return runFrames; // sem idle: usa o frame 0 da corrida (ver ApplyFrame)
    }

    private void ApplyFrame()
    {
        if (sr == null) return;

        // Parado sem idle definido: fica no primeiro frame de corrida, sem animar.
        if (!isMoving && (idleFrames == null || idleFrames.Length == 0))
        {
            if (runFrames != null && runFrames.Length > 0) sr.sprite = runFrames[0];
            return;
        }

        Sprite[] frames = CurrentFrames();
        if (frames == null || frames.Length == 0) return;
        sr.sprite = frames[Mathf.Clamp(frame, 0, frames.Length - 1)];
    }
}