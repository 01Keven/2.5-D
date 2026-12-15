using System.Collections;
using UnityEngine;


[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;

    [SerializeField] private float knockbackTime = 0.25f;
    [SerializeField] private Vector2 knockbackForce = new Vector2(6f, 3f); // x = para os lados, y = para cima
    [SerializeField] private float invulnerableTime = 1.5f;

    [SerializeField] private Transform visual;             
    [SerializeField] private bool spriteFacesRight = true;  
    [SerializeField] private Renderer[] blinkRenderers;    

    private Rigidbody rb;
    private Vector3 moveDir;
    private bool isKnocked;
    private Vector3 spawnPoint;
    private Vector3 visualStartScale;
    private SpriteAnimator spriteAnimator;

    public bool IsInvulnerable { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        spriteAnimator = GetComponentInChildren<SpriteAnimator>();
        spawnPoint = transform.position;
        Transform v = visual != null ? visual : transform;
        visualStartScale = v.localScale;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return; 

        bool canControl = !isKnocked && (GameManager.Instance == null || GameManager.Instance.IsPlaying);

        moveDir = canControl ? CameraRelative(GameInput.Move()) : Vector3.zero;

        if (moveDir.sqrMagnitude > 0.01f) Face(moveDir);

        if (spriteAnimator != null) spriteAnimator.SetMoving(moveDir.sqrMagnitude > 0.01f);
    }

    private void FixedUpdate()
    {
        if (isKnocked) return;
        // Mantém a velocidade vertical (gravidade) e controla só X e Z.
        rb.linearVelocity = new Vector3(moveDir.x * moveSpeed, rb.linearVelocity.y, moveDir.z * moveSpeed);
    }

   
    private Vector3 CameraRelative(Vector2 input)
    {
        if (input == Vector2.zero) return Vector3.zero;

        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;

        Camera cam = Camera.main;
        if (cam != null)
        {
            forward = cam.transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f) forward = cam.transform.up; // câmera olhando 100% para baixo
            forward.y = 0f;
            forward.Normalize();
            right = new Vector3(forward.z, 0f, -forward.x);
        }

        Vector3 dir = forward * input.y + right * input.x;
        return Vector3.ClampMagnitude(dir, 1f);
    }

    private void Face(Vector3 worldDir)
    {
        float side = BillboardSprite.ScreenSign(worldDir);
        if (Mathf.Abs(side) < 0.05f) return;

        float sign = Mathf.Sign(side) * (spriteFacesRight ? 1f : -1f);
        Transform v = visual != null ? visual : transform;
        v.localScale = new Vector3(Mathf.Abs(visualStartScale.x) * sign, visualStartScale.y, visualStartScale.z);
    }

    public void TakeHit(Vector3 sourcePosition)
    {
        if (IsInvulnerable) return;
        StartCoroutine(HitRoutine(sourcePosition));
    }

    private IEnumerator HitRoutine(Vector3 sourcePosition)
    {
        IsInvulnerable = true;
        isKnocked = true;

        if (InventorySystem.Instance != null)
            InventorySystem.Instance.DropOne(transform.position);

        Vector3 away = transform.position - sourcePosition;
        away.y = 0f;
        if (away.sqrMagnitude < 0.0001f) away = Vector3.back;
        away.Normalize();

        rb.linearVelocity = away * knockbackForce.x + Vector3.up * knockbackForce.y;

        yield return new WaitForSeconds(knockbackTime);
        isKnocked = false;

        float elapsed = 0f;
        bool visible = true;
        while (elapsed < invulnerableTime)
        {
            visible = !visible;
            SetVisible(visible);
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        SetVisible(true);
        IsInvulnerable = false;
    }

    private void SetVisible(bool value)
    {
        if (blinkRenderers == null) return;
        foreach (Renderer r in blinkRenderers)
            if (r != null) r.enabled = value;
    }

    public void Respawn()
    {
        StopAllCoroutines();
        isKnocked = false;
        IsInvulnerable = false;
        SetVisible(true);
        transform.position = spawnPoint;
        rb.linearVelocity = Vector3.zero;
    }
}