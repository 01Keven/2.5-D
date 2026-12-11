using UnityEngine;

// Área (Is Trigger) bem embaixo do mapa. Quem cair nela volta ao início.
// Serve de "rede de segurança" caso o carteiro escape do cenário (ou caia em um buraco/lago).
[RequireComponent(typeof(Collider))]
public class FallZone : MonoBehaviour
{
    [SerializeField] private int fallPenalty = 5;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null)
        {
            player.Respawn();
            if (GameManager.Instance != null) GameManager.Instance.AddScore(-fallPenalty);
            if (UIManager.Instance != null) UIManager.Instance.ShowMessage("Você caiu! -" + fallPenalty);
            return;
        }

        DogEnemy dog = other.GetComponentInParent<DogEnemy>();
        if (dog != null) Destroy(dog.gameObject);
    }
}
