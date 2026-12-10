using UnityEngine;
using TMPro;
public class P1StatsManager : MonoBehaviour
{
    public P1StatsUI statsUI;
    public static P1StatsManager Instance;

    [Header("Combat Stats")]
    public int damage;
    public int ammoCount;
    public int currentAmmo;
    public int maxAmmo;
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
    }

    private void Start()
    {
        currentAmmo = maxAmmo;
        currentHealth = maxHealth;
    }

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
