using System.Collections;
using UnityEngine;

// Movimento, pulo e reação ao cachorro. Vai no GameObject "Player".
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 12f;

    [Header("Checagem de chão")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Dano (cachorro)")]
    [SerializeField] private float knockbackTime = 0.25f;
    [SerializeField] private Vector2 knockbackForce = new Vector2(6f, 6f);
    [SerializeField] private float invulnerableTime = 1.5f;

    [Header("Visual")]
    [SerializeField] private Transform visual;          // filho com sprite ou modelo 3D
    [SerializeField] private bool use3DModel = false;   // true = vira girando em Y, em vez de espelhar
    [SerializeField] private Renderer[] blinkRenderers; // o que pisca quando invulnerável

    private Rigidbody2D rb;
    private float inputX;
    private bool isGrounded;
    private bool isKnocked;
    private Vector3 spawnPoint;
    private Vector3 visualStartScale;

    public bool IsInvulnerable { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spawnPoint = transform.position;
        Transform v = visual != null ? visual : transform;
        visualStartScale = v.localScale;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return; // pausado ou fim de jogo

        bool canControl = !isKnocked && (GameManager.Instance == null || GameManager.Instance.IsPlaying);

        inputX = canControl ? GameInput.Horizontal() : 0f;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);

        if (canControl && isGrounded && GameInput.JumpDown())
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

        if (inputX != 0f) Face(inputX);
    }

    private void FixedUpdate()
    {
        if (isKnocked) return;
        rb.linearVelocity = new Vector2(inputX * moveSpeed, rb.linearVelocity.y);
    }

    private void Face(float dir)
    {
        Transform v = visual != null ? visual : transform;
        if (use3DModel)
            v.localRotation = Quaternion.Euler(0f, dir > 0f ? 90f : -90f, 0f);
        else
            v.localScale = new Vector3(Mathf.Abs(visualStartScale.x) * Mathf.Sign(dir), visualStartScale.y, visualStartScale.z);
    }

    // Chamado pelo cachorro quando encosta no carteiro.
    public void TakeHit(Vector2 sourcePosition)
    {
        if (IsInvulnerable) return;
        StartCoroutine(HitRoutine(sourcePosition));
    }

    private IEnumerator HitRoutine(Vector2 sourcePosition)
    {
        IsInvulnerable = true;
        isKnocked = true;

        // A carta cai no chão.
        if (InventorySystem.Instance != null)
            InventorySystem.Instance.DropOne(transform.position);

        float dir = transform.position.x >= sourcePosition.x ? 1f : -1f;
        rb.linearVelocity = new Vector2(knockbackForce.x * dir, knockbackForce.y);

        yield return new WaitForSeconds(knockbackTime);
        isKnocked = false;

        // Fica piscando enquanto está invulnerável.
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

    // Chamado pela FallZone.
    public void Respawn()
    {
        StopAllCoroutines();
        isKnocked = false;
        IsInvulnerable = false;
        SetVisible(true);
        transform.position = spawnPoint;
        rb.linearVelocity = Vector2.zero;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
    }
}
