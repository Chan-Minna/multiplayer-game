using UnityEngine;

// A boost lying on the ground. The first player to touch it (with room in their inventory) takes it.
public class BoostPickup : MonoBehaviour
{
    public ItemSO boost;

    private void OnTriggerEnter2D(Collider2D other)
    {
        BoostInventory inventory = other.GetComponent<BoostInventory>();

        if (inventory == null)
            return;

        if (inventory.AddBoost(boost))
            Destroy(gameObject);
    }
}
