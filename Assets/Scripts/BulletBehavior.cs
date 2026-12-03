using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    public GameObject bulletOwner;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == bulletOwner)
        {
            return;
        }

        P1StatsManager playerHit = other.GetComponent<P1StatsManager>();

        if(playerHit != null)
        {
            playerHit.OnHit();
            Destroy(gameObject);
        }

    }
}
