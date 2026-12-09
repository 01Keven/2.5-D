using UnityEngine;

// Área (Is Trigger) na porta da casa. Aperte E dentro dela para entregar a carta.
[RequireComponent(typeof(Collider2D))]
public class DeliveryZone : MonoBehaviour
{
    [SerializeField] private string houseId = "Casa_01"; // igual ao destinationId da LetterData

    private bool playerInside;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() == null) return;
        playerInside = true;
        if (UIManager.Instance != null) UIManager.Instance.ShowPrompt("[E] Entregar carta");
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() == null) return;
        playerInside = false;
        if (UIManager.Instance != null) UIManager.Instance.HidePrompt();
    }

    private void Update()
    {
        if (!playerInside || Time.timeScale == 0f) return;
        if (GameInput.InteractDown()) TryDeliver();
    }

    private void TryDeliver()
    {
        if (InventorySystem.Instance.TryDeliver(houseId, out LetterData letter))
        {
            if (UIManager.Instance != null) UIManager.Instance.ShowMessage("Entrega feita! +" + letter.Points);
            GameManager.Instance.AddScore(letter.Points);
        }
        else if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowMessage("Você não tem carta para esta casa.");
        }
    }
}
