using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Holds up to 3 temporary boosts for one player and shows them on screen.
// Press the use key (Q for player 1, U for player 2) to use the first boost.
// A boost uses an ItemSO: its damage and speed give a temporary bonus for "duration" seconds.
public class BoostInventory : MonoBehaviour
{
    public Key useKey = Key.Q;
    public int maxBoosts = 3;
    public bool showOnLeft = true;

    private List<ItemSO> boosts = new List<ItemSO>();
    private List<ActiveBoost> activeBoosts = new List<ActiveBoost>();
    private P1StatsManager stats;

    private GUIStyle slotStyle;
    private GUIStyle headerStyle;

    // A boost that is running right now
    private class ActiveBoost
    {
        public string name;
        public int damage;
        public int speed;
        public float timeLeft;
    }

    private void Awake()
    {
        stats = GetComponent<P1StatsManager>();
    }

    public int Count
    {
        get { return boosts.Count; }
    }

    public bool IsFull
    {
        get { return boosts.Count >= maxBoosts; }
    }

    // Returns false if the inventory is full (so a pickup stays on the ground)
    public bool AddBoost(ItemSO boost)
    {
        if (boosts.Count >= maxBoosts)
            return false;

        boosts.Add(boost);
        return true;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current[useKey].wasPressedThisFrame)
            UseFirstBoost();

        // Count down running boosts and remove the ones that ran out
        for (int i = activeBoosts.Count - 1; i >= 0; i--)
        {
            activeBoosts[i].timeLeft -= Time.deltaTime;
            if (activeBoosts[i].timeLeft <= 0f)
            {
                RemoveBonus(activeBoosts[i]);
                activeBoosts.RemoveAt(i);
            }
        }
    }

    private void UseFirstBoost()
    {
        if (boosts.Count == 0 || stats == null)
            return;

        ItemSO boost = boosts[0];
        boosts.RemoveAt(0);

        ActiveBoost active = new ActiveBoost();
        active.name = boost.itemName;
        active.damage = boost.damage;
        active.speed = boost.speed;
        active.timeLeft = boost.duration;

        stats.damage += active.damage;
        stats.speed += active.speed;
        activeBoosts.Add(active);
    }

    private void RemoveBonus(ActiveBoost active)
    {
        if (stats == null)
            return;

        stats.damage -= active.damage;
        stats.speed -= active.speed;
    }

    // Takes away running boosts (used when the player is switched off or a round ends)
    public void ClearActiveBoosts()
    {
        for (int i = 0; i < activeBoosts.Count; i++)
        {
            RemoveBonus(activeBoosts[i]);
        }
        activeBoosts.Clear();
    }

    // Empties everything (used when a new match starts)
    public void ClearAll()
    {
        ClearActiveBoosts();
        boosts.Clear();
    }

    // Timers only run while the player is active, so remove bonuses if the player turns off
    private void OnDisable()
    {
        ClearActiveBoosts();
    }

    private void OnGUI()
    {
        SetupStyles();

        float slotWidth = 110f;
        float slotHeight = 50f;
        float gap = 8f;
        float totalWidth = maxBoosts * slotWidth + (maxBoosts - 1) * gap;

        float startX = 20f;
        if (!showOnLeft)
            startX = Screen.width - totalWidth - 20f;

        float y = Screen.height - slotHeight - 20f;

        GUI.Label(new Rect(startX, y - 50f, totalWidth, 22f),
                  "Boosts - press [" + useKey + "] to use", headerStyle);

        // Show what is running right now
        string activeText = "";
        for (int i = 0; i < activeBoosts.Count; i++)
        {
            activeText += activeBoosts[i].name + " " + activeBoosts[i].timeLeft.ToString("0.0") + "s  ";
        }
        if (activeText != "")
            GUI.Label(new Rect(startX, y - 28f, totalWidth + 100f, 22f), "Active: " + activeText, headerStyle);

        for (int i = 0; i < maxBoosts; i++)
        {
            Rect slotRect = new Rect(startX + i * (slotWidth + gap), y, slotWidth, slotHeight);

            string text = "Empty";
            if (i < boosts.Count)
                text = boosts[i].itemName;

            // The first slot is the one the key will use
            if (i == 0)
                text = "[" + useKey + "] " + text;

            GUI.Box(slotRect, "");
            GUI.Label(slotRect, text, slotStyle);
        }
    }

    private void SetupStyles()
    {
        if (slotStyle != null)
            return;

        slotStyle = new GUIStyle(GUI.skin.label);
        slotStyle.fontSize = 14;
        slotStyle.alignment = TextAnchor.MiddleCenter;
        slotStyle.wordWrap = true;
        slotStyle.normal.textColor = Color.white;

        headerStyle = new GUIStyle(GUI.skin.label);
        headerStyle.fontSize = 14;
        headerStyle.normal.textColor = Color.yellow;
    }
}
