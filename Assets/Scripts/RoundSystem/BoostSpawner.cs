using System.Collections.Generic;
using UnityEngine;

// Spawns random boost pickups on the ground during a round.
// RoundManager starts and stops it. The boosts are the ItemSO files in ItemSOs/Boosts
// (set on the BoostSpawner on the Rounds object). If none are assigned, three default ones are made.
public class BoostSpawner : MonoBehaviour
{
    public ItemSO[] boosts;
    public float spawnInterval = 6f;
    public int maxOnField = 3;
    public Vector2 areaMin = new Vector2(-6f, -3f);
    public Vector2 areaMax = new Vector2(6f, 3f);

    private bool spawning;
    private float timer;
    private List<GameObject> spawned = new List<GameObject>();
    private Sprite pickupSprite;

    private void Awake()
    {
        if (boosts == null || boosts.Length == 0)
            CreateDefaultBoosts();

        // A plain white square sprite, colored per boost type
        Texture2D texture = new Texture2D(4, 4);
        Color[] pixels = new Color[16];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white;
        }
        texture.SetPixels(pixels);
        texture.Apply();
        pickupSprite = Sprite.Create(texture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
    }

    private void CreateDefaultBoosts()
    {
        boosts = new ItemSO[3];
        boosts[0] = MakeBoost("Damage Surge", 3, 0, 8f);
        boosts[1] = MakeBoost("Speed Rush", 0, 50, 8f);
        boosts[2] = MakeBoost("Overdrive", 2, 30, 10f);
    }

    // speed is a percent bonus, same as the upgrade menu
    private ItemSO MakeBoost(string boostName, int damage, int speed, float duration)
    {
        ItemSO boost = ScriptableObject.CreateInstance<ItemSO>();
        boost.itemName = boostName;
        boost.damage = damage;
        boost.speed = speed;
        boost.duration = duration;
        return boost;
    }

    public void StartSpawning()
    {
        spawning = true;
        timer = spawnInterval;
    }

    public void StopAndClear()
    {
        spawning = false;

        for (int i = 0; i < spawned.Count; i++)
        {
            if (spawned[i] != null)
                Destroy(spawned[i]);
        }
        spawned.Clear();
    }

    private void Update()
    {
        if (!spawning)
            return;

        timer -= Time.deltaTime;
        if (timer > 0f)
            return;

        timer = spawnInterval;

        // Forget pickups that were already collected
        spawned.RemoveAll(item => item == null);

        if (spawned.Count < maxOnField)
            SpawnPickup();
    }

    private void SpawnPickup()
    {
        ItemSO boost = boosts[Random.Range(0, boosts.Length)];
        Vector2 position = new Vector2(Random.Range(areaMin.x, areaMax.x), Random.Range(areaMin.y, areaMax.y));

        GameObject pickup = new GameObject("BoostPickup " + boost.itemName);
        pickup.transform.position = position;
        pickup.transform.localScale = new Vector3(0.6f, 0.6f, 1f);

        SpriteRenderer sr = pickup.AddComponent<SpriteRenderer>();
        sr.sortingOrder = 1;

        if (boost.icon != null)
        {
            // Use the sprite set on the boost's Icon field (in ItemSOs/Boosts)
            sr.sprite = boost.icon;
            sr.color = Color.white;
            pickup.transform.localScale = Vector3.one;
        }
        else
        {
            // No sprite yet, so use a colored square
            sr.sprite = pickupSprite;

            if (boost.damage > 0 && boost.speed > 0)
                sr.color = Color.yellow;
            else if (boost.damage > 0)
                sr.color = Color.red;
            else
                sr.color = Color.cyan;
        }

        CircleCollider2D trigger = pickup.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = 0.7f;

        BoostPickup script = pickup.AddComponent<BoostPickup>();
        script.boost = boost;

        spawned.Add(pickup);
    }
}
