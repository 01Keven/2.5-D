using UnityEngine;

// Carta no mundo (prefab "Letter").
// - Carteiro encosta: coleta (se tiver slot livre).
// - Carta no chão (dropada) + cachorro encosta: carta some e perde pontos.
[RequireComponent(typeof(Rigidbody2D))]
public class LetterPickup : MonoBehaviour
{
    [SerializeField] private LetterData data;
    [SerializeField] private float playerGraceTime = 0.6f; // tempo até o carteiro poder pegar a carta dropada
    [SerializeField] private float dogGraceTime = 1.2f;    // tempo até o cachorro poder destruir a carta
    [SerializeField] private int dogDestroyPenalty = 10;

    private bool isDropped;
    private float spawnTime;

    private void Awake()
    {
        spawnTime = Time.time;
        ApplyVisual();
    }

    // Chamado pelo InventorySystem ao dropar/criar a carta.
    public void Setup(LetterData newData, bool dropped)
    {
        data = newData;
        isDropped = dropped;
        spawnTime = Time.time;
        ApplyVisual();
    }

    private void ApplyVisual()
    {
        if (data == null || data.Icon == null) return;
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) sr.sprite = data.Icon;
    }

    private void OnCollisionEnter2D(Collision2D collision) { HandleContact(collision); }
    private void OnCollisionStay2D(Collision2D collision) { HandleContact(collision); }

    private void HandleContact(Collision2D collision)
    {
        float age = Time.time - spawnTime;

        // Carteiro coleta.
        if (collision.collider.GetComponentInParent<PlayerController>() != null)
        {
            if (isDropped && age < playerGraceTime) return;
            if (InventorySystem.Instance != null && InventorySystem.Instance.TryAdd(data))
            {
                if (UIManager.Instance != null) UIManager.Instance.ShowMessage("Carta coletada: " + data.DisplayName);
                Destroy(gameObject);
            }
            else if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowMessage("Mochila cheia!");
            }
            return;
        }

        // Cachorro destrói a carta que já está no chão.
        if (isDropped && collision.collider.GetComponentInParent<DogEnemy>() != null)
        {
            if (age < dogGraceTime) return;
            if (GameManager.Instance != null) GameManager.Instance.AddScore(-dogDestroyPenalty);
            if (UIManager.Instance != null) UIManager.Instance.ShowMessage("O cachorro destruiu a carta! -" + dogDestroyPenalty);
            Destroy(gameObject);
        }
    }
}
