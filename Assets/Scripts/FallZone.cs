using UnityEngine;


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
