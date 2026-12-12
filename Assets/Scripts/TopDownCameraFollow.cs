using UnityEngine;

// NOVO. Vai na Main Camera. A câmera segue o carteiro, olhando de cima (vista 2.5D).
// NÃO use junto com o Cinemachine Brain: escolha um dos dois.
public class TopDownCameraFollow : MonoBehaviour
{
    [Header("Alvo")]
    [Tooltip("Deixe vazio para achar o Player sozinho (procura o PlayerController).")]
    [SerializeField] private Transform target;
    [SerializeField] private float targetHeight = 0.8f;   // ponto que a câmera mira (altura do peito)

    [Header("Ângulo e distância")]
    [SerializeField, Range(20f, 85f)] private float pitch = 55f;   // inclinação (90 = de cima pra baixo)
    [SerializeField] private float yaw = 0f;                       // giro em volta do carteiro (0 = olha para +Z)
    [SerializeField] private float distance = 14f;

    [Header("Suavização")]
    [SerializeField] private float smoothTime = 0.15f;             // 0 = cola no alvo

    private Vector3 velocity;

    private void Start()
    {
        FindTarget();
        SnapToTarget();
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            FindTarget();
            if (target == null) return;
        }

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focus = target.position + Vector3.up * targetHeight;
        Vector3 desired = focus - rot * Vector3.forward * distance;

        transform.position = smoothTime <= 0f
            ? desired
            : Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
        transform.rotation = rot;
    }

    private void FindTarget()
    {
        if (target != null) return;
        PlayerController player = FindAnyObjectByType<PlayerController>();
        if (player != null) target = player.transform;
    }

    private void SnapToTarget()
    {
        if (target == null) return;
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        transform.position = target.position + Vector3.up * targetHeight - rot * Vector3.forward * distance;
        transform.rotation = rot;
    }
}