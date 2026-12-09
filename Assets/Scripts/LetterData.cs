using UnityEngine;

// ScriptableObject: um "molde" de carta. Criar em:
// Botão direito na pasta > Create > Jogo do Carteiro > Carta
[CreateAssetMenu(fileName = "NovaCarta", menuName = "Jogo do Carteiro/Carta")]
public class LetterData : ScriptableObject
{
    [SerializeField] private string displayName = "Carta";
    [SerializeField] private string destinationId = "Casa_01"; // igual ao houseId da DeliveryZone
    [SerializeField] private Sprite icon;                      // ícone mostrado no slot
    [SerializeField] private int points = 25;

    public string DisplayName => displayName;
    public string DestinationId => destinationId;
    public Sprite Icon => icon;
    public int Points => points;
}
