using UnityEngine;
using TMPro;

// Sits on one player's upgrade panel and holds the text boxes that UpgradeMenu fills in.
// The title and controls text are typed into the scene, so they are not changed by code.
public class UpgradePanelUI : MonoBehaviour
{
    public TMP_Text statsHeaderText;  // "Your current stats" / "Your new stats"
    public TMP_Text statsText;
    public TMP_Text pickedText;       // what the player picked so far
    public TMP_Text pickCountText;    // "Pick 1 of 2"
    public TMP_Text waitText;         // shown once the player is done picking

    public GameObject optionsList;    // the grid that holds the option rows
    public TMP_Text[] optionTexts;    // one text per option row
}
