using UnityEngine;
using UnityEngine.UI;

public class P1UITracker : MonoBehaviour
{
    public Sprite emptyHeart;
    public Sprite fullHeart;
    public Image[] hearts;
    public P1StatsManager statsManager;

    public Sprite emptyAmmo;
    public Sprite fullAmmo;
    public Image[] ammo;
    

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
            }
            else
            {
                ammo[y].sprite = emptyAmmo;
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

    }
}
