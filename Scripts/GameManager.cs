using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    // Singleton for easy access (Encapsulation)
    public static GameManager Instance { get; private set; }

    [Header("Prefabs")]
    [SerializeField] private GameObject alienPrefab;
    [SerializeField] private GameObject playerPrefab;

    [Header("Game Settings")]
    [SerializeField] private int aliensToKillToWin = 5;

    // Level settings structure (Encapsulation)
    private struct LevelSettings
    {
        public int initialPlayerLives;
        public int bulletsPerShot;
        public Vector2[] spawnPositions;
    }

    private int currentLevel = 1;
    private int aliensKilledThisLevel = 0;
    private LevelSettings level1Settings;
    private LevelSettings level2Settings;
    private GameObject currentPlayer;

    private void Awake()
    {
        // Singleton initialization
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeLevels();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        StartLevel(1);
    }

    // Encapsulation: Hides the complex setup of level data.
    private void InitializeLevels()
    {
        // Level 1: 3 lives, 1 bullet
        level1Settings = new LevelSettings
        {
            initialPlayerLives = 3,
            bulletsPerShot = 1,
            spawnPositions = new Vector2[]
            {
                new Vector2(-3, 4), new Vector2(-1, 4), new Vector2(1, 4), new Vector2(3, 4), new Vector2(0, 5)
            }
        };

        // Level 2: 5 lives, 2 bullets
        level2Settings = new LevelSettings
        {
            initialPlayerLives = 5,
            bulletsPerShot = 2,
            spawnPositions = new Vector2[]
            {
                new Vector2(-4, 4), new Vector2(-2, 4), new Vector2(0, 4), new Vector2(2, 4), new Vector2(4, 4),
                new Vector2(-3, 5), new Vector2(-1, 5), new Vector2(1, 5), new Vector2(3, 5)
            }
        };
    }

    public void StartLevel(int level)
    {
        Debug.Log("Starting Level " + level);
        currentLevel = level;
        aliensKilledThisLevel = 0;

        // Clear existing objects (if any)
        if (currentPlayer != null) Destroy(currentPlayer);
        GameObject[] aliens = GameObject.FindGameObjectsWithTag("Alien");
        foreach (GameObject alien in aliens) Destroy(alien);

        LevelSettings settings = (level == 1) ? level1Settings : level2Settings;

        // Spawn Player
        currentPlayer = Instantiate(playerPrefab, new Vector3(0, -4, 0), Quaternion.identity);
        currentPlayer.GetComponent<PlayerController>().Setup(settings.initialPlayerLives, settings.bulletsPerShot);

        // Spawn Aliens
        foreach (Vector2 pos in settings.spawnPositions)
        {
            Instantiate(alienPrefab, pos, Quaternion.identity);
        }
    }

    // Encapsulation: Public method to update game state after an alien dies.
    public void AlienDestroyed()
    {
        aliensKilledThisLevel++;
        Debug.Log("Alien destroyed. Total killed this level: " + aliensKilledThisLevel);

        if (aliensKilledThisLevel >= aliensToKillToWin)
        {
            LevelCompleted();
        }
    }

    // Encapsulation: Public method for Player to call when it dies.
    public void PlayerDied()
    {
        Debug.Log("Game Over!");
        // Simplified: just restart the current level when the player dies.
        StartLevel(currentLevel);
    }

    private void LevelCompleted()
    {
        Debug.Log("Level " + currentLevel + " completed!");
        if (currentLevel == 1)
        {
            StartLevel(2);
        }
        else
        {
            Debug.Log("You Win! Game Completed.");
        }
    }
}