using UnityEngine;

public class P1StatsManager : MonoBehaviour
{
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
}
