using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float bulletSpeed = 20f;

    private P1StatsManager statsManager;

    private void Awake()
    {
        statsManager = GetComponent<P1StatsManager>();
    }

    public void OnShoot(InputValue input)
    {
        Vector2 shootDirection = input.Get<Vector2>();

        if (shootDirection == Vector2.zero)
        {
            return;
        }

        if(statsManager != null)
        {
            statsManager.currentAmmo--;
            Debug.Log("remaining ammo" + statsManager.currentAmmo);
        }

        GameObject bullet = Object.Instantiate(bulletPrefab, transform.position, transform.rotation);
        bullet.GetComponent<Rigidbody2D>().AddForce(shootDirection * bulletSpeed, ForceMode2D.Impulse);

        BulletBehavior bulletScript = bullet.GetComponent<BulletBehavior>();
        if(bulletScript != null)
        {
            bulletScript.bulletOwner = gameObject;
        }


        //if(shootDirection != Vector2.zero)
        //{
        //    GameObject bullet = Object.Instantiate(bulletPrefab, transform.position, transform.rotation);
        //    bullet.GetComponent<Rigidbody2D>().AddForce(shootDirection * bulletSpeed, ForceMode2D.Impulse);
        //
        //    BulletBehavior bulletScript = bullet.GetComponent<BulletBehavior>();
        //    if(bulletScript != null)
        //    {
        //        bulletScript.bulletOwner = gameObject;
        //    }
        //}
    }
}
