using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

// Runs a best of N match between two players.
// A round ends when a player is knocked out. After each round (unless the match
// is over) both players pick an upgrade, then the next round starts.
public class RoundManager : MonoBehaviour
{
    public P1StatsManager player1;
    public P1StatsManager player2;
    public PlayerShooting player1Shooting;
    public PlayerShooting player2Shooting;
    public UpgradeMenu upgradeMenu;
    public BoostSpawner boostSpawner;   // optional, created automatically if empty

    [Header("Match Settings")]
    public int roundsToWin = 3;      // 3 rounds to win = best of 5
    public float roundEndDelay = 2f; // seconds to show the round result

    [Header("UI (TextMeshPro, on the GameUI canvas)")]
    public TMP_Text roundText;        // "Round 1"
    public TMP_Text scoreText;        // "P1: 0  -  P2: 0"
    public TMP_Text firstToText;      // "First to 3"
    public GameObject messagePanel;   // shown only while there is a message
    public TMP_Text messageText;
    public BoostPanelUI player1BoostPanel;
    public BoostPanelUI player2BoostPanel;

    [Header("Audio")]
    public AudioSource upgradeMusic;
    public AudioSource battleMusic;

    private enum State { StartMenu, Fighting, RoundOver, Upgrading, MatchOver }
    private State state;

    private StartMenu startMenu;   // created automatically in Start

    private int p1Wins;
    private int p2Wins;
    private int roundNumber = 1;
    private string message = "";
    private float timer;

    private Vector3 p1StartPos;
    private Vector3 p2StartPos;

    // Saved so the match can be restarted from scratch
    private int p1StartDamage, p1StartSpeed, p1StartMaxHealth;
    private int p2StartDamage, p2StartSpeed, p2StartMaxHealth;
    private float p1StartBulletSpeed, p2StartBulletSpeed;

    private void Start()
    {
        p1StartPos = player1.transform.position;
        p2StartPos = player2.transform.position;

        p1StartDamage = player1.damage;
        p1StartSpeed = player1.speed;
        p1StartMaxHealth = player1.maxHealth;
        p2StartDamage = player2.damage;
        p2StartSpeed = player2.speed;
        p2StartMaxHealth = player2.maxHealth;
        p1StartBulletSpeed = player1Shooting.bulletSpeed;
        p2StartBulletSpeed = player2Shooting.bulletSpeed;

        // Temporary boosts: Q for player 1, U for player 2 (added automatically)
        BoostInventory p1Boosts = AddBoostInventory(player1, Key.Q, player1BoostPanel);
        BoostInventory p2Boosts = AddBoostInventory(player2, Key.U, player2BoostPanel);

        if (boostSpawner == null)
            boostSpawner = gameObject.AddComponent<BoostSpawner>();

        // The upgrade menu offers the same items that spawn on the ground
        upgradeMenu.player1Boosts = p1Boosts;
        upgradeMenu.player2Boosts = p2Boosts;
        upgradeMenu.itemChoices = boostSpawner.boosts;

        // The start menu uses the same font as the round text
        startMenu = gameObject.AddComponent<StartMenu>();
        if (roundText != null)
            startMenu.font = roundText.font;

        ShowStartMenu();
    }

    private void ShowStartMenu()
    {
        state = State.StartMenu;
        message = "";
        player1.gameObject.SetActive(false);
        player2.gameObject.SetActive(false);
        battleMusic.Stop();
        upgradeMusic.Play();
        startMenu.Show();
    }

    private void Update()
    {
        if (state == State.StartMenu)
        {
            if (Keyboard.current != null &&
                (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame))
            {
                startMenu.Hide();
                StartRound();
            }
        }
        else if (state == State.Fighting)
        {
            CheckForRoundEnd();
        }
        else if (state == State.RoundOver)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                state = State.Upgrading;
                message = "";
                player1.gameObject.SetActive(false);
                player2.gameObject.SetActive(false);
                upgradeMenu.Open();
            }
        }
        else if (state == State.Upgrading)
        {
            if (upgradeMenu.IsFinished)
            {
                roundNumber++;
                StartRound();
            }
        }
        else if (state == State.MatchOver)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
                RestartMatch();

            // M reloads the whole scene, which resets everything and opens the start menu for new players
            if (Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        UpdateUI();
    }

    private void StartRound()
    {
        upgradeMusic.Stop();
        battleMusic.Play();
        // Remove any bullets left over from the last round
        BulletBehavior[] oldBullets = FindObjectsByType<BulletBehavior>(FindObjectsSortMode.None);
        for (int i = 0; i < oldBullets.Length; i++)
        {
            Destroy(oldBullets[i].gameObject);
        }

        ResetPlayer(player1, p1StartPos);
        ResetPlayer(player2, p2StartPos);

        message = "";
        state = State.Fighting;
        boostSpawner.StartSpawning();
    }

    private BoostInventory AddBoostInventory(P1StatsManager player, Key key, BoostPanelUI panel)
    {
        BoostInventory inventory = player.GetComponent<BoostInventory>();
        if (inventory == null)
            inventory = player.gameObject.AddComponent<BoostInventory>();

        inventory.useKey = key;
        inventory.panel = panel;
        return inventory;
    }

    private void ResetPlayer(P1StatsManager player, Vector3 startPos)
    {
        player.gameObject.SetActive(true);
        player.transform.position = startPos;
        // Every round starts at full health (maxHealth goes up with Max Health upgrades)
        player.currentHealth = player.maxHealth;

        // Full clip and no reload at the start of every round
        PlayerShooting shooting = player.GetComponent<PlayerShooting>();
        if (shooting != null)
            shooting.RefillAmmo();

        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        if (body != null)
            body.linearVelocity = Vector2.zero;
    }

    private void CheckForRoundEnd()
    {
        bool p1Dead = !player1.gameObject.activeSelf;
        bool p2Dead = !player2.gameObject.activeSelf;

        if (!p1Dead && !p2Dead)
            return;

        boostSpawner.StopAndClear();

        if (p1Dead && p2Dead)
        {
            message = "Draw! Round replays";
            battleMusic.Stop();
            upgradeMusic.Play();
            roundNumber--; // the replay keeps the same round number
        }
        else if (p2Dead)
        {
            p1Wins++;
            battleMusic.Stop();
            upgradeMusic.Play();
            message = "Player 1 wins the round!";
        }
        else
        {
            p2Wins++;
            battleMusic.Stop();
            upgradeMusic.Play();
            message = "Player 2 wins the round!";
        }

        if (p1Wins >= roundsToWin)
        {
            message = "PLAYER 1 WINS THE MATCH!\nPress R to play again\nPress M for the start menu";
            state = State.MatchOver;
        }
        else if (p2Wins >= roundsToWin)
        {
            message = "PLAYER 2 WINS THE MATCH!\nPress R to play again\nPress M for the start menu";
            state = State.MatchOver;
        }
        else
        {
            timer = roundEndDelay;
            state = State.RoundOver;
        }
    }

    private void RestartMatch()
    {
        p1Wins = 0;
        p2Wins = 0;
        roundNumber = 1;

        player1.GetComponent<BoostInventory>().ClearAll();
        player2.GetComponent<BoostInventory>().ClearAll();

        player1.damage = p1StartDamage;
        player1.speed = p1StartSpeed;
        player1.maxHealth = p1StartMaxHealth;
        player2.damage = p2StartDamage;
        player2.speed = p2StartSpeed;
        player2.maxHealth = p2StartMaxHealth;
        player1Shooting.bulletSpeed = p1StartBulletSpeed;
        upgradeMenu.ResetRounds();
        player2Shooting.bulletSpeed = p2StartBulletSpeed;

        StartRound();
    }

    // Writes the score and round message into the TextMeshPro texts
    private void UpdateUI()
    {
        if (roundText != null)
            roundText.text = "Round " + roundNumber;

        if (scoreText != null)
            scoreText.text = "P1: " + p1Wins + "  -  P2: " + p2Wins;

        if (firstToText != null)
            firstToText.text = "First to " + roundsToWin;

        if (messageText != null)
            messageText.text = message;

        if (messagePanel != null)
            messagePanel.SetActive(message != "");
    }
}
