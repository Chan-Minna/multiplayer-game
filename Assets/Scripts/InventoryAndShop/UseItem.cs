using System.Collections;
using UnityEngine;

public class UseItem : MonoBehaviour
{
    public void ApplyItemEffects(ItemSO itemSO)
    {
        //FOR LATER HEALTH SYSTEM

        //if(itemSO.currentHealth > 0)
        //    P1StatsManager.Instance.UpdateHealth(itemSO.currentHealth);

        //if (itemSO.maxHealth > 0)
        //    P1StatsManager.Instance.UpdateMaxHealth(itemSO.maxHealth);

        if (itemSO.speed > 0)
            P1StatsManager.Instance.UpdateSpeed(itemSO.speed);

        if (itemSO.duration > 0)
            StartCoroutine(EffectTimer(itemSO, itemSO.duration));
    }

    private IEnumerator EffectTimer(ItemSO itemSO, float duration)
    {
        yield return new WaitForSeconds(duration);

        //FOR LATER HEALTH SYSTEM

        //if(itemSO.currentHealth > 0)
        //    P1StatsManager.Instance.UpdateHealth(-itemSO.currentHealth);

        //if (itemSO.maxHealth > 0)
        //    P1StatsManager.Instance.UpdateMaxHealth(-itemSO.maxHealth);

        if (itemSO.speed > 0)
            P1StatsManager.Instance.UpdateSpeed(-itemSO.speed);

       
    }

}
