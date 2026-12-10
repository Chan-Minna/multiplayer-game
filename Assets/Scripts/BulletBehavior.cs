using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    public GameObject bulletOwner;

    public float borderMargin = 1f;
    private Camera mainCamera; 
    private Rigidbody2D body;

    void Start()
    {
        mainCamera = Camera.main;
        body = GetComponent<Rigidbody2D>();
        FaceMoveDirection();
    }

    
    private void FaceMoveDirection()
    {
        if (body == null)
            return;

        Vector2 direction = body.linearVelocity;
        if (direction.sqrMagnitude < 0.01f)
            return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

   
    void Update()
    {
        FaceMoveDirection();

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

        // other.tag never throws, even if the Obstacle tag is missing from the Tag Manager
        if (other.tag == "Obstacle")
        {
            Destroy(gameObject);
            return;
        }

        P1StatsManager playerHit = other.GetComponent<P1StatsManager>();

        if (playerHit != null)
        {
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
