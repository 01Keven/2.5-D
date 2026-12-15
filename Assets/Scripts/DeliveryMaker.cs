using System.Collections.Generic;
using UnityEngine;


public class DeliveryMarker : MonoBehaviour
{
    public static readonly List<DeliveryMarker> All = new List<DeliveryMarker>();
   
    [SerializeField] private DeliveryZone zone;
    [SerializeField] private string houseId = "Casa_01";

    [SerializeField] private Transform arrow;        
    [SerializeField] private float bobHeight = 0.3f;   
    [SerializeField] private float bobSpeed = 3f;      
    [SerializeField] private float spinSpeed = 0f;     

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