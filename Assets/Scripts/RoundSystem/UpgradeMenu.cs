using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// Two side by side upgrade menus, one for each player.
// Player 1: W/S (or A/D) to move, Tab to confirm.
// Player 2: Up/Down (or Left/Right) arrows to move, Enter to confirm.
//
// Each round every player makes several picks: 2 picks after round 1, 3 after round 2, and so on.
// Every pick can be a standard upgrade or a usable item (items are hidden when the boost slots are full).
// Standard upgrades get stronger every time the menu opens, so later rounds are tougher.
public class UpgradeMenu : MonoBehaviour
{
    public P1StatsManager player1Stats;
    public P1StatsManager player2Stats;
    public PlayerShooting player1Shooting;
    public PlayerShooting player2Shooting;

    [Header("Upgrade Scaling (per round)")]
    public int damageFirstRound = 1;   // round 1 gives +1 damage
    public int damagePerRound = 2;     // each later round adds this much more (+1, +3, +5, ...)
    public int speedPercentPerRound = 10;  // +10%, +20%, +30%, ...
    public int healthPerRound = 1;     // +1, +2, +3, ...

    [Header("Picks")]
    public int firstRoundPicks = 2;    // picks in round 1, +1 more each round

    // RoundManager fills these in when the game starts
    [HideInInspector] public int baseHealth = 3;
    [HideInInspector] public BoostInventory player1Boosts;
    [HideInInspector] public BoostInventory player2Boosts;
    [HideInInspector] public ItemSO[] itemChoices;

    public float resultsTime = 2f;   // seconds the new stats stay on screen after both finish

    [Header("UI (TextMeshPro, on the GameUI canvas)")]
    public GameObject menuCanvas;          // the whole upgrade menu, hidden while fighting
    public UpgradePanelUI player1Panel;
    public UpgradePanelUI player2Panel;
    public Color optionColor = Color.white;
    public Color selectedColor = Color.yellow;

    // RoundManager checks this to know when both players are done
    public bool IsFinished;

    private bool isOpen;
    private float resultsTimer;
    private int upgradeRound;   // how many times the menu has opened (1 = first menu)
    private int picksPerPlayer;

    // Everything we need to know about one player's menu
    private class PlayerMenu
    {
        public P1StatsManager stats;
        public BoostInventory boosts;
        public int selection;
        public int picksDone;
        public bool finished;
        public List<int> options = new List<int>();   // 0 = Damage, 1 = Speed, 2 = Health, 3+ = item number + 3
        public string chosen = "";                    // list of what they picked so far
    }

    private PlayerMenu p1 = new PlayerMenu();
    private PlayerMenu p2 = new PlayerMenu();

    private bool warnedAboutRows;

    private void Start()
    {
        // The menu stays hidden until the first round is over
        if (menuCanvas != null)
            menuCanvas.SetActive(false);
    }

    public void Open()
    {
        upgradeRound++;
        picksPerPlayer = firstRoundPicks + (upgradeRound - 1);

        p1.stats = player1Stats;
        p1.boosts = player1Boosts;
        p2.stats = player2Stats;
        p2.boosts = player2Boosts;

        StartMenu(p1);
        StartMenu(p2);

        isOpen = true;
        IsFinished = false;
        resultsTimer = resultsTime;

        if (menuCanvas != null)
            menuCanvas.SetActive(true);

        // Fill in the panels right away so the placeholder text never shows
        UpdatePanel(player1Panel, p1);
        UpdatePanel(player2Panel, p2);
    }

    private void StartMenu(PlayerMenu menu)
    {
        menu.selection = 0;
        menu.picksDone = 0;
        menu.finished = false;
        menu.chosen = "";
        BuildOptions(menu);
    }

    // Called when a new match starts so upgrades start weak again
    public void ResetRounds()
    {
        upgradeRound = 0;
    }

    // How much of each standard upgrade the players get this round
    private int GetDamageAmount()
    {
        return damageFirstRound + damagePerRound * (upgradeRound - 1);
    }

    private int GetSpeedPercent()
    {
        return speedPercentPerRound * upgradeRound;
    }

    private int GetHealthAmount()
    {
        return healthPerRound * upgradeRound;
    }

    // Works out what this player can pick right now
    private void BuildOptions(PlayerMenu menu)
    {
        menu.options.Clear();
        menu.options.Add(0);
        menu.options.Add(1);
        menu.options.Add(2);

        // Every pick can also be a usable item, as long as there is room for it
        bool canPickItem = menu.boosts != null && !menu.boosts.IsFull && itemChoices != null;

        if (canPickItem)
        {
            for (int i = 0; i < itemChoices.Length; i++)
            {
                menu.options.Add(3 + i);
            }
        }

        if (menu.selection >= menu.options.Count)
            menu.selection = 0;
    }

    private string GetOptionText(int option)
    {
        if (option == 0)
            return "Damage +" + GetDamageAmount();
        if (option == 1)
            return "Speed +" + GetSpeedPercent() + "%";
        if (option == 2)
            return "Max Health +" + GetHealthAmount();

        return "ITEM: " + ItemText(itemChoices[option - 3]);
    }

    private string ItemText(ItemSO item)
    {
        string text = item.itemName + " (";
        if (item.damage > 0)
            text += "+" + item.damage + " dmg ";
        if (item.speed > 0)
            text += "+" + item.speed + "% spd ";
        text += item.duration + "s)";
        return text;
    }

    private void Update()
    {
        if (!isOpen || Keyboard.current == null)
            return;

        Keyboard keyboard = Keyboard.current;

        // Player 1 (WASD + Tab)
        HandleInput(p1,
                    keyboard.wKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame,
                    keyboard.sKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame,
                    keyboard.tabKey.wasPressedThisFrame);

        // Player 2 (Arrow keys + Enter)
        HandleInput(p2,
                    keyboard.upArrowKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame,
                    keyboard.downArrowKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame,
                    keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame);

        // Both players used all their picks, so close the menu after a short look at the new stats
        if (p1.finished && p2.finished)
        {
            resultsTimer -= Time.deltaTime;
            if (resultsTimer <= 0f)
            {
                isOpen = false;
                IsFinished = true;

                if (menuCanvas != null)
                    menuCanvas.SetActive(false);
                return;
            }
        }

        UpdatePanel(player1Panel, p1);
        UpdatePanel(player2Panel, p2);
    }

    private void HandleInput(PlayerMenu menu, bool up, bool down, bool confirm)
    {
        if (menu.finished)
            return;

        if (up)
            menu.selection = MoveSelection(menu.selection, -1, menu.options.Count);
        if (down)
            menu.selection = MoveSelection(menu.selection, 1, menu.options.Count);

        if (confirm)
        {
            int option = menu.options[menu.selection];

            // Write the text first, because applying an upgrade changes the numbers
            string text = GetOptionText(option);
            ApplyOption(option, menu);

            if (menu.chosen != "")
                menu.chosen += "\n";
            menu.chosen += text;

            menu.picksDone++;
            if (menu.picksDone >= picksPerPlayer)
            {
                menu.finished = true;
            }
            else
            {
                menu.selection = 0;
                BuildOptions(menu);
            }
        }
    }

    // Moves up or down the list and wraps around at the ends
    private int MoveSelection(int current, int direction, int count)
    {
        current += direction;

        if (current < 0)
            current = count - 1;
        if (current >= count)
            current = 0;

        return current;
    }

    private void ApplyOption(int option, PlayerMenu menu)
    {
        if (option == 0)
            menu.stats.damage += GetDamageAmount();
        else if (option == 1)
            menu.stats.speed += GetSpeedPercent();   // speed stat is a percent bonus
        else if (option == 2)
            menu.stats.maxHealth += GetHealthAmount();
        else
            menu.boosts.AddBoost(itemChoices[option - 3]);

        if (menu.stats.statsUI != null)
            menu.stats.statsUI.UpdateAllStats();
    }

    private string StatsText(PlayerMenu menu)
    {
        // Base damage is 1 and health starts at baseHealth
        string text = "Damage: " + (1 + menu.stats.damage) + "\n"
                    + "Speed: +" + menu.stats.speed + "%\n"
                    + "Health: " + (baseHealth + menu.stats.maxHealth);

        if (menu.boosts != null)
            text += "\nItems held: " + menu.boosts.Count + "/" + menu.boosts.maxBoosts;

        return text;
    }

    // Writes one player's menu into the TextMeshPro texts on their panel
    private void UpdatePanel(UpgradePanelUI panel, PlayerMenu menu)
    {
        if (panel == null)
            return;

        // Current stats are always visible
        if (panel.statsHeaderText != null)
            panel.statsHeaderText.text = menu.finished ? "Your new stats" : "Your current stats";

        if (panel.statsText != null)
            panel.statsText.text = StatsText(menu);

        // What they picked so far
        if (panel.pickedText != null)
            panel.pickedText.text = menu.chosen == "" ? "Nothing yet" : menu.chosen;

        // When this player is done, hide the options and show the wait message
        if (panel.optionsList != null)
            panel.optionsList.SetActive(!menu.finished);

        if (panel.pickCountText != null)
        {
            panel.pickCountText.gameObject.SetActive(!menu.finished);
            panel.pickCountText.text = "Pick " + (menu.picksDone + 1) + " of " + picksPerPlayer;
        }

        if (panel.waitText != null)
        {
            panel.waitText.gameObject.SetActive(menu.finished);
            panel.waitText.text = (p1.finished && p2.finished) ? "Next round starting..." : "Waiting for other player...";
        }

        if (menu.finished || panel.optionTexts == null)
            return;

        if (menu.options.Count > panel.optionTexts.Length && !warnedAboutRows)
        {
            warnedAboutRows = true;
            Debug.LogWarning("UpgradeMenu: there are more options than option rows. Add more rows to the Options grid.");
        }

        // Fill one row per option and hide the rows that are not needed
        for (int i = 0; i < panel.optionTexts.Length; i++)
        {
            TMP_Text row = panel.optionTexts[i];
            if (row == null)
                continue;

            // The row's background (the text's parent) is what gets shown or hidden
            GameObject rowObject = row.transform.parent.gameObject;

            if (i >= menu.options.Count)
            {
                rowObject.SetActive(false);
                continue;
            }

            rowObject.SetActive(true);

            string line = GetOptionText(menu.options[i]);
            if (i == menu.selection)
            {
                row.text = "> " + line + " <";
                row.color = selectedColor;
            }
            else
            {
                row.text = line;
                row.color = optionColor;
            }
        }
    }
}
