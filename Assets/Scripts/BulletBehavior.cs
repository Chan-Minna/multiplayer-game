using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    public GameObject bulletOwner;

    // Bullets are destroyed when they get this far past the edge of the camera view
    public float borderMargin = 1f;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    // Remove bullets that left the screen so they don't pile up forever
    void Update()
    {
        if (mainCamera == null)
            return;

        float halfHeight = mainCamera.orthographicSize + borderMargin;
        float halfWidth = mainCamera.orthographicSize * mainCamera.aspect + borderMargin;
        Vector3 center = mainCamera.transform.position;

        if (Mathf.Abs(transform.position.x - center.x) > halfWidth
            || Mathf.Abs(transform.position.y - center.y) > halfHeight)
        {
            Destroy(gameObject);
        }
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
            // Base damage is 1, plus the shooter's damage stat
            int hitDamage = 1;
            if (bulletOwner != null)
            {
                P1StatsManager ownerStats = bulletOwner.GetComponent<P1StatsManager>();
                if (ownerStats != null)
                    hitDamage += ownerStats.damage;
            }

            playerHit.OnHit(hitDamage);
            Destroy(gameObject);
        }

    }
}
