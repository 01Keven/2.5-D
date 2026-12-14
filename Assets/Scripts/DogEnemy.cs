using UnityEngine;

// Cachorro caramelo: patrulha, persegue o carteiro (no plano do chão) e derruba a carta.
// Vai em cada cachorro (prefab "Dog"). A origem do objeto fica nos PÉS do cachorro.
[RequireComponent(typeof(Rigidbody))]
public class DogEnemy : MonoBehaviour
{
    [Header("Velocidades")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float chaseSpeed = 4.5f;   // menor que a do carteiro (6)

    [Header("Patrulha e detecção")]
    [SerializeField] private Vector3 patrolDirection = Vector3.right; // eixo de ida e volta (no chão)
    [SerializeField] private float patrolDistance = 3f;
    [SerializeField] private float detectRange = 7f;
    [SerializeField] private float loseInterestRange = 10f;

    [Header("Ataque")]
    [SerializeField] private float attackCooldown = 1.5f;

    [Header("Obstáculos (casas, cercas)")]
    [SerializeField] private LayerMask obstacleLayer;          // layer "Obstacle". Vazio = não checa.
    [SerializeField] private float obstacleCheckDistance = 0.8f;

    [Header("Bordas (água, buracos) - opcional")]
    [SerializeField] private LayerMask groundLayer;            // layer "Ground". Vazio = não checa.
    [SerializeField] private float ledgeCheckOffset = 0.6f;
    [SerializeField] private float ledgeCheckDistance = 1.5f;

    [Header("Visual (sprite 2D)")]
    [SerializeField] private Transform visual;
    [SerializeField] private bool spriteFacesRight = true;

    private Rigidbody rb;
    private Transform target;
    private Vector3 startPos;
    private Vector3 patrolAxis;
    private int patrolDir = 1;
    private bool chasing;
    private float nextAttackTime;
    private Vector3 visualStartScale;
    private SpriteAnimator spriteAnimator;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        spriteAnimator = GetComponentInChildren<SpriteAnimator>();
        startPos = transform.position;

        patrolAxis = patrolDirection;
        patrolAxis.y = 0f;
        patrolAxis = patrolAxis.sqrMagnitude < 0.0001f ? Vector3.right : patrolAxis.normalized;

        Transform v = visual != null ? visual : transform;
        visualStartScale = v.localScale;
    }

    private void Start()
    {
        PlayerController player = FindAnyObjectByType<PlayerController>();
        if (player != null) target = player.transform;
    }

    private void FixedUpdate()
    {
        if (target == null) return;

        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;
        float dist = toTarget.magnitude;

        if (!chasing && dist <= detectRange) chasing = true;
        else if (chasing && dist > loseInterestRange) chasing = false;

        Vector3 dir;
        float speed;

        if (chasing)
        {
            dir = dist > 0.01f ? toTarget / dist : Vector3.zero;
            speed = CanMove(dir) ? chaseSpeed : 0f; // não cai da borda nem encosta na parede
        }
        else
        {
            float along = Vector3.Dot(transform.position - startPos, patrolAxis);
            if (along > patrolDistance) patrolDir = -1;
            else if (along < -patrolDistance) patrolDir = 1;

            dir = patrolAxis * patrolDir;
            if (!CanMove(dir))
            {
                patrolDir = -patrolDir;
                dir = -dir;
            }
            speed = patrolSpeed;
        }

        rb.linearVelocity = new Vector3(dir.x * speed, rb.linearVelocity.y, dir.z * speed);
        if (dir.sqrMagnitude > 0.01f) Face(dir);

        // Animação: corre quando está se movendo, idle quando parado (ex.: na parede).
        if (spriteAnimator != null) spriteAnimator.SetMoving(speed > 0.01f && dir.sqrMagnitude > 0.01f);
    }

    private bool CanMove(Vector3 dir)
    {
        if (dir.sqrMagnitude < 0.0001f) return true;

        // Parede / casa / cerca à frente?
        if (obstacleLayer.value != 0)
        {
            Vector3 o = transform.position + Vector3.up * 0.3f;
            if (Physics.Raycast(o, dir, obstacleCheckDistance, obstacleLayer, QueryTriggerInteraction.Ignore))
                return false;
        }

        // Chão à frente? (evita cair em água/buraco)
        if (groundLayer.value != 0)
        {
            Vector3 o = transform.position + dir * ledgeCheckOffset + Vector3.up * 0.5f;
            if (!Physics.Raycast(o, Vector3.down, ledgeCheckDistance, groundLayer, QueryTriggerInteraction.Ignore))
                return false;
        }

        return true;
    }

    private void Face(Vector3 worldDir)
    {
        float side = BillboardSprite.ScreenSign(worldDir);
        if (Mathf.Abs(side) < 0.05f) return;

        float sign = Mathf.Sign(side) * (spriteFacesRight ? 1f : -1f);
        Transform v = visual != null ? visual : transform;
        v.localScale = new Vector3(Mathf.Abs(visualStartScale.x) * sign, visualStartScale.y, visualStartScale.z);
    }

    private void OnCollisionEnter(Collision collision) { TryAttack(collision); }
    private void OnCollisionStay(Collision collision) { TryAttack(collision); }

    private void TryAttack(Collision collision)
    {
        if (Time.time < nextAttackTime) return;

        PlayerController player = collision.collider.GetComponentInParent<PlayerController>();
        if (player == null || player.IsInvulnerable) return;

        nextAttackTime = Time.time + attackCooldown;
        player.TakeHit(transform.position);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, loseInterestRange);

        Vector3 axis = patrolDirection; axis.y = 0f;
        axis = axis.sqrMagnitude < 0.0001f ? Vector3.right : axis.normalized;
        Vector3 center = Application.isPlaying ? startPos : transform.position;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(center - axis * patrolDistance, center + axis * patrolDistance);
    }
}