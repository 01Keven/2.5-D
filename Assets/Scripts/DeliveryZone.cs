using UnityEngine;

// Área (Is Trigger) na porta da casa. Aperte E dentro dela para entregar a carta.
[RequireComponent(typeof(Collider))]
public class DeliveryZone : MonoBehaviour
{
    [SerializeField] private string houseId = "Casa_01"; // igual ao destinationId da LetterData

    private bool playerInside;

    public string HouseId => houseId;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerController>() == null) return;
        playerInside = true;
        if (UIManager.Instance != null) UIManager.Instance.ShowPrompt("[E] Entregar carta");
    }

    private void OnTriggerExit(Collider other)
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
            GameManager gm = GameManager.Instance;
            gm.RegisterDelivery(letter.Points); // pontos + tempo extra
            if (UIManager.Instance != null)
                UIManager.Instance.ShowMessage("Entrega feita! +" + letter.Points + " pontos  +" + Mathf.RoundToInt(gm.TimeBonus) + "s");
        }
        else if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowMessage("Você não tem carta para esta casa.");
        }
    }
}