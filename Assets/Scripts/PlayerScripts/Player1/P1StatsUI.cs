using UnityEngine;
using TMPro;

public class P1StatsUI : MonoBehaviour
{
    public GameObject[] statsSlots;

    private void Start()
    {
       UpdateAllStats();
    }

    public void UpdateDamage()
    {
        statsSlots[0].GetComponentInChildren<TMP_Text>().text = $"Damage: {P1StatsManager.Instance.damage}";
    }
    public void UpdateSpeed()
    {
        statsSlots[1].GetComponentInChildren<TMP_Text>().text = $"Speed: {P1StatsManager.Instance.speed}";
    }
    public void UpdateMaxHealth()
    {
        statsSlots[2].GetComponentInChildren<TMP_Text>().text = $"Max Health: {P1StatsManager.Instance.maxHealth}";
    }
    public void UpdateAmmoCount()
    {
        statsSlots[3].GetComponentInChildren<TMP_Text>().text = $"Ammo Count: {P1StatsManager.Instance.ammoCount}";
    }

    public void UpdateAllStats()
    {
        UpdateDamage();
        UpdateSpeed();
        UpdateMaxHealth();
        UpdateAmmoCount();
    }
}
