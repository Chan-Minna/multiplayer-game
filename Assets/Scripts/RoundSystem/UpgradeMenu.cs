using UnityEngine;
using UnityEngine.InputSystem;

// Two side by side upgrade menus, one for each player.
// Player 1: W/S (or A/D) to move, Tab to confirm.
// Player 2: Up/Down (or Left/Right) arrows to move, Enter to confirm.
// Upgrades get stronger every time the menu opens, so later rounds are tougher.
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

    // RoundManager sets this so the menu can show total health
    [HideInInspector] public int baseHealth = 3;

    // RoundManager checks this to know when both players are done
    public bool IsFinished;

    public float resultsTime = 2f;   // seconds the new stats stay on screen after both confirm

    private bool isOpen;
    private float resultsTimer;
    private int upgradeRound;   // how many times the menu has opened (1 = first menu)
    private int p1Selection;
    private int p2Selection;
    private bool p1Confirmed;
    private bool p2Confirmed;
    private string p1Choice = "";
    private string p2Choice = "";

    private string[] upgradeNames = { "Damage", "Speed", "Max Health" };

    private GUIStyle titleStyle;
    private GUIStyle optionStyle;
    private GUIStyle infoStyle;
    private GUIStyle statStyle;

    public void Open()
    {
        isOpen = true;
        IsFinished = false;
        resultsTimer = resultsTime;
        upgradeRound++;
        p1Selection = 0;
        p2Selection = 0;
        p1Confirmed = false;
        p2Confirmed = false;
        p1Choice = "";
        p2Choice = "";
    }

    // Called when a new match starts so upgrades start weak again
    public void ResetRounds()
    {
        upgradeRound = 0;
    }

    // How much of an upgrade the players get this round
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

    private string GetOptionText(int index)
    {
        if (index == 0)
            return "Damage +" + GetDamageAmount();
        if (index == 1)
            return "Speed +" + GetSpeedPercent() + "%";
        return "Max Health +" + GetHealthAmount();
    }

    private void Update()
    {
        if (!isOpen || Keyboard.current == null)
            return;

        Keyboard keyboard = Keyboard.current;

        // Player 1 (WASD + Tab)
        if (!p1Confirmed)
        {
            if (keyboard.wKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame)
                p1Selection = MoveSelection(p1Selection, -1);

            if (keyboard.sKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame)
                p1Selection = MoveSelection(p1Selection, 1);

            if (keyboard.tabKey.wasPressedThisFrame)
            {
                p1Choice = GetOptionText(p1Selection);
                ApplyUpgrade(p1Selection, player1Stats);
                p1Confirmed = true;
            }
        }

        // Player 2 (Arrow keys + Enter)
        if (!p2Confirmed)
        {
            if (keyboard.upArrowKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
                p2Selection = MoveSelection(p2Selection, -1);

            if (keyboard.downArrowKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
                p2Selection = MoveSelection(p2Selection, 1);

            if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
            {
                p2Choice = GetOptionText(p2Selection);
                ApplyUpgrade(p2Selection, player2Stats);
                p2Confirmed = true;
            }
        }

        // Both players picked, so close the menu after a short look at the new stats
        if (p1Confirmed && p2Confirmed)
        {
            resultsTimer -= Time.deltaTime;
            if (resultsTimer <= 0f)
            {
                isOpen = false;
                IsFinished = true;
            }
        }
    }

    // Moves up or down the list and wraps around at the ends
    private int MoveSelection(int current, int direction)
    {
        current += direction;

        if (current < 0)
            current = upgradeNames.Length - 1;
        if (current >= upgradeNames.Length)
            current = 0;

        return current;
    }

    private void ApplyUpgrade(int index, P1StatsManager stats)
    {
        if (index == 0)
            stats.damage += GetDamageAmount();
        else if (index == 1)
            stats.speed += GetSpeedPercent();   // speed stat is a percent bonus
        else if (index == 2)
            stats.maxHealth += GetHealthAmount();

        if (stats.statsUI != null)
            stats.statsUI.UpdateAllStats();
    }

    private string StatsText(P1StatsManager stats)
    {
        // Base damage is 1 and health starts at baseHealth
        return "Damage: " + (1 + stats.damage) + "\n"
             + "Speed: +" + stats.speed + "%\n"
             + "Health: " + (baseHealth + stats.maxHealth);
    }

    private void OnGUI()
    {
        if (!isOpen)
            return;

        SetupStyles();

        float panelWidth = Screen.width * 0.4f;
        float panelHeight = Screen.height * 0.7f;
        float top = Screen.height * 0.15f;

        DrawPanel(Screen.width * 0.07f, top, panelWidth, panelHeight,
                  "PLAYER 1", "W/S to move, Tab to confirm",
                  p1Selection, p1Confirmed, p1Choice, player1Stats);

        DrawPanel(Screen.width * 0.53f, top, panelWidth, panelHeight,
                  "PLAYER 2", "Arrows to move, Enter to confirm",
                  p2Selection, p2Confirmed, p2Choice, player2Stats);
    }

    private void DrawPanel(float x, float y, float width, float height, string title,
                           string controls, int selection, bool confirmed, string choice,
                           P1StatsManager stats)
    {
        GUI.Box(new Rect(x, y, width, height), "");

        GUI.Label(new Rect(x, y + 10, width, 40), title, titleStyle);
        GUI.Label(new Rect(x, y + 50, width, 25), controls, infoStyle);

        // Current stats are always visible
        GUI.Label(new Rect(x, y + 85, width, 25), confirmed ? "Your new stats" : "Your current stats", infoStyle);
        GUI.Label(new Rect(x, y + 110, width, 80), StatsText(stats), statStyle);

        if (confirmed)
        {
            GUI.Label(new Rect(x, y + 230, width, 40), "You chose: " + choice, optionStyle);
            GUI.Label(new Rect(x, y + 280, width, 40), (p1Confirmed && p2Confirmed) ? "Next round starting..." : "Waiting for other player...", infoStyle);
            return;
        }

        for (int i = 0; i < upgradeNames.Length; i++)
        {
            string line = GetOptionText(i);
            if (i == selection)
                line = "> " + line + " <";

            GUI.Label(new Rect(x, y + 220 + i * 50, width, 40), line, optionStyle);
        }
    }

    private void SetupStyles()
    {
        if (titleStyle != null)
            return;

        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 28;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.white;

        optionStyle = new GUIStyle(GUI.skin.label);
        optionStyle.fontSize = 22;
        optionStyle.alignment = TextAnchor.MiddleCenter;
        optionStyle.normal.textColor = Color.yellow;

        infoStyle = new GUIStyle(GUI.skin.label);
        infoStyle.fontSize = 16;
        infoStyle.alignment = TextAnchor.MiddleCenter;
        infoStyle.normal.textColor = Color.white;

        statStyle = new GUIStyle(GUI.skin.label);
        statStyle.fontSize = 18;
        statStyle.alignment = TextAnchor.UpperCenter;
        statStyle.normal.textColor = Color.cyan;
    }
}
