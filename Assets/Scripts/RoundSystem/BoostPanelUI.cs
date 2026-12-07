using UnityEngine;
using TMPro;

// Sits on a player's boost canvas and holds the text boxes that BoostInventory fills in.
// RoundManager gives each player's BoostInventory one of these.
public class BoostPanelUI : MonoBehaviour
{
    public TMP_Text headerText;   // "Boosts - press [Q] to use"
    public TMP_Text activeText;   // boosts that are running right now
    public TMP_Text[] slotTexts;  // one text per boost slot (inside the grid layout)
}
