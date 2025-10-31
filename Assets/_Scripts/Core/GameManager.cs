using BumStorane.Networking;
using UnityEngine;
using UnityEngine.Assertions;
using System;
using System.Collections.Generic;

/// <summary>
/// The central hub for managing game state and coordinating major systems.
/// This class follows the singleton pattern to ensure only one instance exists.
/// It acts as a coordinator, not a "God Object," by using events to decouple systems.
/// </summary>
public class GameManager : MonoBehaviour
{
    /// <summary>
    /// The static singleton instance of the GameManager.
    /// </summary>
    public static GameManager Instance { get; private set; }

    #region Events
    // Using C# events for a decoupled and high-performance event system.
    // Other systems (UI, Audio, etc.) can subscribe to these without needing a reference to the GameManager.
    public static event Action OnNewGameStarted;
    public static event Action OnGameLoaded;
    public static event Action OnGameSaved;
    public static event Action OnPlayerDied;
    public static event Action OnPlayerRespawned;
    public static event Action OnPlayerLeveledUp;
    #endregion

    #region System References
    // Use [SerializeField] private to expose fields to the Inspector while protecting them from other scripts.
    // This improves encapsulation and makes dependencies explicit.
    [Header("Core Game Systems")]
    [SerializeField, Tooltip("The ScriptableObject containing all item definitions.")]
    public ItemDatabase itemDatabase;
    [SerializeField, Tooltip("Manages restaurant gameplay mechanics.")]
    private RestaurantManager restaurantManager;
    [SerializeField, Tooltip("Manages the day/night cycle and in-game time.")]
    private DayNightCycle dayNightCycle;
    [SerializeField, Tooltip("Manages weather patterns and effects.")]
    private WeatherManager weatherManager;

    // References to singleton managers can be useful for debugging or initial setup,
    // but other scripts should access them via their own 'Instance' property.
    [Header("Singleton Managers (for validation)")]
    [SerializeField] private AchievementManager achievementManager;
    [SerializeField] private QuestManager questManager;
    [SerializeField] private SettingsManager settingsManager;
    [SerializeField] private SaveManager saveManager;
    [SerializeField] private TutorialManager tutorialManager;
    [SerializeField] private DialogueSystem dialogueSystem;
    [SerializeField] private UIManager uiManager;

    [Header("Networking")]
    [SerializeField] private GameNetworkManager networkManager;
    [SerializeField] private SteamLobbyManager steamLobbyManager;
    #endregion

    private void Awake()
    {
        // --- Singleton Pattern Implementation ---
        // This is a robust and standard way to implement a MonoBehaviour singleton.
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Debug.LogWarning("Duplicate GameManager found. Destroying the new one.");
            Destroy(gameObject);
            return; // Stop execution for the duplicate instance
        }

        // --- Dependency Validation ---
        // Instead of slow FindObjectOfType calls or creating systems at runtime,
        // we validate that they are correctly assigned in the editor.
        // This is a "fail-fast" approach, making configuration errors obvious during development.
        Assert.IsNotNull(itemDatabase, "ItemDatabase is not assigned in the GameManager inspector.");
        Assert.IsNotNull(restaurantManager, "RestaurantManager is not assigned in the GameManager inspector.");
        Assert.IsNotNull(dayNightCycle, "DayNightCycle is not assigned in the GameManager inspector.");
        Assert.IsNotNull(weatherManager, "WeatherManager is not assigned in the GameManager inspector.");
        // Note: We don't need to validate singleton systems like QuestManager here,
        // as they should manage their own existence. However, having the field can be useful for quick access in the inspector.
    }

    private void Start()
    {
        InitializeGame();
    }

    private void InitializeGame()
    {
        // Correct string interpolation syntax.
        // It's safe to access itemDatabase here because Assert in Awake would have caught it if it were null.
        Debug.Log($"Game Initialized. Item Database contains {itemDatabase.items.Count} items.");

        // Other initialization logic can go here. For example, setting up the initial game state.
    }

    #region Game State Management
    /// <summary>
    /// Starts a new game, resetting relevant data and invoking the OnNewGameStarted event.
    /// </summary>
    public void StartNewGame()
    {
        Debug.Log("Starting a new game...");
        // TODO: Add new game logic (e.g., reset player stats, clear inventory).
        OnNewGameStarted?.Invoke();
    }

    /// <summary>
    /// Loads game data using the SaveManager and invokes the OnGameLoaded event.
    /// </summary>
    public void LoadGame()
    {
        saveManager?.LoadGame();
        Debug.Log("Game loaded");
        OnGameLoaded?.Invoke();
    }

    /// <summary>
    /// Saves the current game state using the SaveManager and invokes the OnGameSaved event.
    /// </summary>
    public void SaveGame()
    {
        saveManager?.SaveGame();
        Debug.Log("Game saved");
        OnGameSaved?.Invoke();
    }
    #endregion

    #region Game Events
    /// <summary>
    /// Handles player death and invokes the OnPlayerDied event.
    /// </summary>
    public void OnPlayerDeath()
    {
        Debug.Log("Player has died");
        // TODO: Implement player death logic
        OnPlayerDied?.Invoke();
    }

    /// <summary>
    /// Handles player respawn and invokes the OnPlayerRespawned event.
    /// </summary>
    public void OnPlayerRespawn()
    {
        Debug.Log("Player has respawned");
        // TODO: Implement player respawn logic
        OnPlayerRespawned?.Invoke();
    }

    /// <summary>
    /// Handles player level up and invokes the OnPlayerLeveledUp event.
    /// </summary>
    public void OnLevelUp()
    {
        Debug.Log("Player has leveled up");
        // TODO: Implement level up logic
        OnPlayerLeveledUp?.Invoke();
    }
    #endregion
}
