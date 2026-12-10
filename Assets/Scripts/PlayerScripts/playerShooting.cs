using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float bulletSpeed = 20f;

    [Header("Reload (read by the UI tracker)")]
    public bool isReloading;
    public float reloadTimer; // seconds left until the reload is done

    public AudioSource bulletSound;

    private P1StatsManager statsManager;

    private void Awake()
    {
        statsManager = GetComponent<P1StatsManager>();
    }

    private void Update()
    {
        if (isReloading)
        {
            reloadTimer -= Time.deltaTime;

            if (reloadTimer <= 0f)
            {
                FinishReload();
            }
        }
    }

    public void OnShoot(InputValue input)
    {
        Vector2 shootDirection = input.Get<Vector2>();

        if (shootDirection == Vector2.zero)
        {
            return;
        }

        if (statsManager != null)
        {
            // Can't shoot while reloading or with an empty clip
            if (isReloading || statsManager.currentAmmo <= 0)
            {
                return;
            }

            statsManager.currentAmmo--;
        }
        
        if (bulletSound != null)
        {
            bulletSound.Play();
        }

        GameObject bullet = Object.Instantiate(bulletPrefab, transform.position, transform.rotation);
        bullet.GetComponent<Rigidbody2D>().AddForce(shootDirection * bulletSpeed, ForceMode2D.Impulse);

        BulletBehavior bulletScript = bullet.GetComponent<BulletBehavior>();
        if (bulletScript != null)
        {
            bulletScript.bulletOwner = gameObject;
        }

        // Out of bullets, so reload automatically
        if (statsManager != null && statsManager.currentAmmo <= 0)
        {
            StartReload();
        }
    }

    // Called by the "Reload" action (R for player 1, O for player 2)
    public void OnReload(InputValue input)
    {
        StartReload();
    }

    public void StartReload()
    {
        if (statsManager == null || isReloading)
        {
            return;
        }

        // Clip is already full, nothing to reload
        if (statsManager.currentAmmo >= statsManager.maxAmmo)
        {
            return;
        }

        isReloading = true;
        reloadTimer = statsManager.reloadTime;
    }

    private void FinishReload()
    {
        isReloading = false;
        reloadTimer = 0f;
        statsManager.currentAmmo = statsManager.maxAmmo;
    }

    // Used at the start of every round so both players begin with a full clip
    public void RefillAmmo()
    {
        if (statsManager == null)
        {
            statsManager = GetComponent<P1StatsManager>();
        }

        isReloading = false;
        reloadTimer = 0f;

        if (statsManager != null)
        {
            statsManager.currentAmmo = statsManager.maxAmmo;
        }
    }

    // 0 when a reload just started, 1 when it is done. Used for the reload bar.
    public float GetReloadProgress()
    {
        if (!isReloading || statsManager == null || statsManager.reloadTime <= 0f)
        {
            return 1f;
        }

        return 1f - (reloadTimer / statsManager.reloadTime);
    }
}
