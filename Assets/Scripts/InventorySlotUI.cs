using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Um slot da mochila na HUD. Vai em cada Slot_1, Slot_2, Slot_3.
public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI label;

    public void SetItem(LetterData letter)
    {
        iconImage.enabled = true;
        iconImage.sprite = letter.Icon;
        label.text = letter.DisplayName;
    }

    public void SetEmpty()
    {
        iconImage.enabled = false;
        iconImage.sprite = null;
        label.text = "";
    }
}
