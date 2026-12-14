using System.Collections.Generic;
using UnityEngine;

// NOVO. Marcador 3D (setinha vermelha) em cima da caixa de correio / porta da casa.
// - Fica INVISÍVEL até o carteiro pegar uma carta que tem esta casa como destino.
// - Quando está visível, sobe e desce (animação).
// - Some de novo quando a carta é entregue ou derrubada.
//
// Estrutura:  Marker (este script)  ->  Arrow (o objeto 3D que aparece/some)
public class DeliveryMarker : MonoBehaviour
{
    // Lista de todos os marcadores da cena (usada pela seta da tela).
    public static readonly List<DeliveryMarker> All = new List<DeliveryMarker>();

    [Header("Destino")]
    [Tooltip("Opcional: arraste a DeliveryZone desta casa. Se vazio, usa o House Id abaixo.")]
    [SerializeField] private DeliveryZone zone;
    [SerializeField] private string houseId = "Casa_01";

    [Header("Seta 3D")]
    [SerializeField] private Transform arrow;          // o objeto 3D que aparece e some
    [SerializeField] private float bobHeight = 0.3f;   // quanto sobe/desce
    [SerializeField] private float bobSpeed = 3f;      // velocidade da animação
    [SerializeField] private float spinSpeed = 0f;     // graus por segundo (0 = sem girar)

    private Vector3 arrowStartLocalPos;
    private bool subscribed;

    public bool IsShowing { get; private set; }
    public string HouseId => zone != null ? zone.HouseId : houseId;
    public Vector3 TargetPosition => transform.position;

    private void Awake()
    {
        if (arrow != null) arrowStartLocalPos = arrow.localPosition;
        SetShown(false); // começa invisível
    }

    private void OnEnable()
    {
        if (!All.Contains(this)) All.Add(this);
    }

    private void OnDisable()
    {
        All.Remove(this);
    }

    private void Start()
    {
        if (InventorySystem.Instance != null)
        {
            InventorySystem.Instance.OnChanged += Refresh;
            subscribed = true;
        }
        Refresh();
    }

    private void OnDestroy()
    {
        if (subscribed && InventorySystem.Instance != null)
            InventorySystem.Instance.OnChanged -= Refresh;
    }

    private void Refresh()
    {
        bool hasLetter = InventorySystem.Instance != null && InventorySystem.Instance.HasLetterFor(HouseId);
        SetShown(hasLetter);
    }

    private void SetShown(bool shown)
    {
        IsShowing = shown;
        if (arrow == null) return;

        arrow.gameObject.SetActive(shown);
        if (shown) arrow.localPosition = arrowStartLocalPos;
    }

    private void Update()
    {
        if (!IsShowing || arrow == null) return;

        float offset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        arrow.localPosition = arrowStartLocalPos + Vector3.up * offset;

        if (spinSpeed != 0f)
            arrow.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }
}