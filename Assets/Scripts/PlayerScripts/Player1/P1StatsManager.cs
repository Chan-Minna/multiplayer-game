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
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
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
        statsUI.UpdateAllStats();
    }

    public void OnHit()
    {
        if (currentHealth <= 1)
        {
            gameObject.SetActive(false);
            return;
        }

        currentHealth--;
        Debug.Log(gameObject.name + "player hit, " + currentHealth + "hearts remaining");
    }
}
