using UnityEngine;
using TMPro;
public class P1StatsManager : MonoBehaviour
{
    public P1StatsUI statsUI;
    public static P1StatsManager Instance;

    [Header("Combat Stats")]
    public int damage;
    public int ammoCount;
    public float weaponRange;
    public float knockbackForce;
    public float knockbackTime;
    public float stunTime;
    public float reloadTime;

    [Header("Movement Stats")]
    public int speed;

    [Header("Health Stats")]
    public int maxHealth;
    public int currentHealth;

    
    private void Awake()
    {
        // Both players use this script, so we must not destroy the second one.
        // Instance is only used by the inventory and stat menu (player 1).
        if (Instance == null)
            Instance = this;
    }

    //FOR LATER HEALTH SYSTEM

    //public void UpdateMaxHealth(int amount)
    //{
    //    maxHealth += amount;
    //    healthText.text = "HP: " + currentHealth + "/ " + maxHealth;
    //}

    //public void UpdateHealth(int amount)
    //{
    //    currentHealth += amount
    //    if (currentHealth >= maxHealth)
    //      {
    //          currentHealth = maxHealth;
    //      }
    //    healthText.text = $"HP: {currentHealth} / {maxHealth}";
    //}

    public void UpdateSpeed(int amount)
    {
        speed += amount;
        if (statsUI != null)
            statsUI.UpdateAllStats();
    }

    public void OnHit(int hitDamage = 1)
    {
        currentHealth -= hitDamage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            gameObject.SetActive(false);
            return;
        }

        Debug.Log(gameObject.name + "player hit, " + currentHealth + "hearts remaining");
    }
}

// updated for rounds
