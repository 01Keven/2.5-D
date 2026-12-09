using UnityEngine;

// Cachorro caramelo: patrulha, persegue o carteiro e derruba a carta.
// Vai em cada cachorro (prefab "Dog").
[RequireComponent(typeof(Rigidbody2D))]
public class DogEnemy : MonoBehaviour
{
    [Header("Velocidades")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float chaseSpeed = 4.5f;   // menor que a do carteiro (6)

    [Header("Patrulha e detecção")]
    [SerializeField] private float patrolDistance = 3f;
    [SerializeField] private float detectRange = 7f;
    [SerializeField] private float loseInterestRange = 10f;

    [Header("Ataque")]
    [SerializeField] private float attackCooldown = 1.5f;

    [Header("Borda de plataforma")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float ledgeCheckOffsetX = 0.6f;
    [SerializeField] private float ledgeCheckDistance = 1.2f;

    [Header("Visual")]
    [SerializeField] private Transform visual;
    [SerializeField] private bool use3DModel = false;

    private Rigidbody2D rb;
    private Transform target;
    private float startX;
    private int patrolDir = 1;
    private bool chasing;
    private float nextAttackTime;
    private Vector3 visualStartScale;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startX = transform.position.x;
        Transform v = visual != null ? visual : transform;
        visualStartScale = v.localScale;
    }

    private void Start()
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null) target = player.transform;
    }

    private void FixedUpdate()
    {
        if (target == null) return;

        float dist = Vector2.Distance(transform.position, target.position);
        if (!chasing && dist <= detectRange) chasing = true;
        else if (chasing && dist > loseInterestRange) chasing = false;

        float dir;
        float speed;

        if (chasing)
        {
            dir = Mathf.Sign(target.position.x - transform.position.x);
            speed = GroundAhead(dir) ? chaseSpeed : 0f; // não cai da plataforma
        }
        else
        {
            if (transform.position.x > startX + patrolDistance) patrolDir = -1;
            else if (transform.position.x < startX - patrolDistance) patrolDir = 1;
            if (!GroundAhead(patrolDir)) patrolDir = -patrolDir;

            dir = patrolDir;
            speed = patrolSpeed;
        }

        rb.linearVelocity = new Vector2(dir * speed, rb.linearVelocity.y);
        Face(dir);
    }

    private bool GroundAhead(float dir)
    {
        Vector2 origin = (Vector2)transform.position + new Vector2(dir * ledgeCheckOffsetX, 0f);
        return Physics2D.Raycast(origin, Vector2.down, ledgeCheckDistance, groundLayer);
    }

    private void Face(float dir)
    {
        Transform v = visual != null ? visual : transform;
        if (use3DModel)
            v.localRotation = Quaternion.Euler(0f, dir > 0f ? 90f : -90f, 0f);
        else
            v.localScale = new Vector3(Mathf.Abs(visualStartScale.x) * Mathf.Sign(dir), visualStartScale.y, visualStartScale.z);
    }

    private void OnCollisionEnter2D(Collision2D collision) { TryAttack(collision); }
    private void OnCollisionStay2D(Collision2D collision) { TryAttack(collision); }

    private void TryAttack(Collision2D collision)
    {
        if (Time.time < nextAttackTime) return;

        PlayerController player = collision.collider.GetComponentInParent<PlayerController>();
        if (player == null || player.IsInvulnerable) return;

        nextAttackTime = Time.time + attackCooldown;
        player.TakeHit(transform.position);
    }
}
