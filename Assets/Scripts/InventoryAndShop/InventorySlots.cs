using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
public class InventorySlots : MonoBehaviour, IPointerClickHandler
{
    public ItemSO itemSO;
    public int quantity;

    public Image itemImage;
    public TMP_Text quantityText;

    private InventoryManager inventoryManager;


    private void Start()
    {
        inventoryManager = GetComponentInParent<InventoryManager>();
    }


    public void OnPointerClick(PointerEventData eventData)
    {
        if(quantity > 0)
        {
            //need to add keybinds instead
            if(eventData.button == PointerEventData.InputButton.Left )
            {
                if (itemSO.currentHealth > 0 && P1StatsManager.Instance.currentHealth >= P1StatsManager.Instance.maxHealth)
                    return;

                inventoryManager.UseItem(this);
            }
        }
    }

    public void UpdateUI()
    {
        if (itemSO != null)
        {
            itemImage.sprite = itemSO.icon;
            itemImage.gameObject.SetActive(true);
            quantityText.text = quantity.ToString();
        }
        else
        {
            itemImage.gameObject.SetActive(false);
            quantityText.text = "";
        }
    }
}
