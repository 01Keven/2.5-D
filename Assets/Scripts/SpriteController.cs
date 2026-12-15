using UnityEngine;


[RequireComponent(typeof(SpriteRenderer))]
public class SpriteAnimator : MonoBehaviour
{
    [SerializeField] private Sprite[] idleFrames;
    [SerializeField] private Sprite[] runFrames;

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
        return runFrames; 
    }

    private void ApplyFrame()
    {
        if (sr == null) return;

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