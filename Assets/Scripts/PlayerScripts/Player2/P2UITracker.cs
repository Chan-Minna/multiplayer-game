using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class P2UITracker : MonoBehaviour
{
    public Sprite emptyHeart;
    public Sprite fullHeart;
    public Image[] hearts;
    public P1StatsManager statsManager;

    public Sprite emptyAmmo;
    public Sprite fullAmmo;
    public Image[] ammo;

    [Header("Ammo text and reload bar")]
    public PlayerShooting shooting;
    public TMP_Text ammoText;        // "Ammo 5 / 5" or "Reloading..."
    public GameObject reloadBar;     // only shown while reloading
    public Image reloadBarFill;      // Image Type = Filled, fills up during the reload
    public Color emptyAmmoColor = new Color(1f, 1f, 1f, 0.25f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < statsManager.currentHealth)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }

            if (i < statsManager.maxHealth)
            {
                hearts[i].enabled = true;
            }
            else
            {
                hearts[i].enabled = false;
            }
        }

        for (int y = 0; y < ammo.Length; y++)
        {
            if (y < statsManager.currentAmmo)
            {
                ammo[y].sprite = fullAmmo;
                ammo[y].color = Color.white;
            }
            else
            {
                // No empty bullet sprite yet, so fade the full one instead
                if (emptyAmmo != null)
                    ammo[y].sprite = emptyAmmo;
                else
                    ammo[y].sprite = fullAmmo;

                ammo[y].color = emptyAmmoColor;
            }
            if (y < statsManager.maxAmmo)
            {
                ammo[y].enabled = true;
            }
            else
            {
                ammo[y].enabled = false;
            }

        }

        UpdateAmmoText();
    }

    private void UpdateAmmoText()
    {
        bool reloading = shooting != null && shooting.isReloading;

        if (ammoText != null)
        {
            if (reloading)
            {
                ammoText.text = "Reloading...";
            }
            else if (statsManager.currentAmmo <= 0)
            {
                ammoText.text = "Empty!";
            }
            else
            {
                ammoText.text = "Ammo " + statsManager.currentAmmo + " / " + statsManager.maxAmmo;
            }
        }

        if (reloadBar != null)
        {
            reloadBar.SetActive(reloading);
        }

        if (reloadBarFill != null && shooting != null)
        {
            reloadBarFill.fillAmount = shooting.GetReloadProgress();
        }
    }
}
