using UnityEngine;

// NOVO. Seta na TELA (UI) que aponta para a casa onde o carteiro deve entregar a carta.
// - Aparece na borda da tela, apontando para o destino mais próximo.
// - Só existe se o carteiro estiver carregando uma carta (usa os DeliveryMarker ativos).
//
// IMPORTANTE: este script vai no objeto "Canvas" (ou "HUD"), NUNCA na própria seta,
// porque ele liga e desliga a seta.
public class OffscreenIndicator : MonoBehaviour
{
    [Header("Seta (UI)")]
    [SerializeField] private RectTransform arrow;        // Image da seta, filho do Canvas. Sprite apontando para CIMA.
    [SerializeField] private float edgeMargin = 80f;     // distância da borda da tela
    [Tooltip("Ajuste fino da rotação. O script espera um sprite apontando para CIMA. " +
             "Se a seta aponta ao contrário, ponha 180. Se aponta 90° errado, ponha 90 ou -90.")]
    [SerializeField] private float rotationOffset = 0f;
    [Tooltip("Marque só se a seta ficar na borda OPOSTA da tela (lado contrário ao da casa).")]
    [SerializeField] private bool invertPosition = false;

    [Header("Comportamento")]
    [SerializeField] private bool hideWhenTargetVisible = true; // some quando a casa já aparece na tela
    [Range(0.5f, 1f)]
    [SerializeField] private float visibleArea = 0.92f;  // até onde conta como "na tela" (1 = borda exata)

    [Header("Pulsar (opcional)")]
    [SerializeField] private float pulseAmount = 0.1f;
    [SerializeField] private float pulseSpeed = 4f;

    private RectTransform canvasRect;
    private Camera cam;
    private Transform player;

    private void Start()
    {
        Canvas canvas = arrow != null ? arrow.GetComponentInParent<Canvas>() : GetComponentInParent<Canvas>();
        if (canvas != null) canvasRect = canvas.rootCanvas.GetComponent<RectTransform>();

        PlayerController p = FindAnyObjectByType<PlayerController>();
        if (p != null) player = p.transform;

        if (arrow != null) arrow.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        if (arrow == null || canvasRect == null) return;

        if (cam == null) cam = Camera.main;
        DeliveryMarker target = FindClosestTarget();

        if (target == null || cam == null)
        {
            SetArrowActive(false);
            return;
        }

        Vector3 vp = cam.WorldToViewportPoint(target.TargetPosition);

        float low = 0.5f - visibleArea * 0.5f;
        float high = 0.5f + visibleArea * 0.5f;
        bool onScreen = vp.z > 0f && vp.x > low && vp.x < high && vp.y > low && vp.y < high;

        if (onScreen && hideWhenTargetVisible)
        {
            SetArrowActive(false);
            return;
        }

        SetArrowActive(true);

        // Posição do alvo em relação ao centro da tela, em unidades do Canvas.
        Vector2 size = canvasRect.rect.size;
        Vector2 pos = new Vector2((vp.x - 0.5f) * size.x, (vp.y - 0.5f) * size.y);
        if (vp.z < 0f) pos = -pos; // alvo atrás da câmera
        if (pos.sqrMagnitude < 1f) pos = Vector2.up;
        if (invertPosition) pos = -pos;

        Vector2 dir = pos.normalized;

        // Leva a seta até a borda da tela, na direção do alvo.
        Vector2 half = size * 0.5f - new Vector2(edgeMargin, edgeMargin);
        float sx = Mathf.Abs(dir.x) > 0.0001f ? half.x / Mathf.Abs(dir.x) : float.MaxValue;
        float sy = Mathf.Abs(dir.y) > 0.0001f ? half.y / Mathf.Abs(dir.y) : float.MaxValue;
        float s = Mathf.Min(sx, sy);

        arrow.anchoredPosition = dir * s;
        arrow.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f + rotationOffset);

        float pulse = 1f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * pulseAmount;
        arrow.localScale = Vector3.one * pulse;
    }

    private DeliveryMarker FindClosestTarget()
    {
        DeliveryMarker best = null;
        float bestDist = float.MaxValue;
        Vector3 from = player != null ? player.position : Vector3.zero;

        foreach (DeliveryMarker m in DeliveryMarker.All)
        {
            if (m == null || !m.IsShowing) continue;
            float d = (m.TargetPosition - from).sqrMagnitude;
            if (d < bestDist)
            {
                bestDist = d;
                best = m;
            }
        }
        return best;
    }

    private void SetArrowActive(bool active)
    {
        if (arrow.gameObject.activeSelf != active) arrow.gameObject.SetActive(active);
    }
}