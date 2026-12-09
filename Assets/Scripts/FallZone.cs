using UnityEngine;

// Área (Is Trigger) embaixo do mapa. Quem cair nela volta ao início.
[RequireComponent(typeof(Collider2D))]
public class FallZone : MonoBehaviour
{
    [SerializeField] private int fallPenalty = 5;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null)
        {
            player.Respawn();
            if (GameManager.Instance != null) GameManager.Instance.AddScore(-fallPenalty);
            if (UIManager.Instance != null) UIManager.Instance.ShowMessage("Você caiu! -" + fallPenalty);
            return;
        }

        if (other.GetComponentInParent<DogEnemy>() != null)
            Destroy(other.GetComponentInParent<DogEnemy>().gameObject);
    }
}
