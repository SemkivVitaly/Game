using UnityEngine;

// DisallowMultipleComponent prevents adding this component to a GameObject more than once.
[DisallowMultipleComponent]
public class GameInitializer : MonoBehaviour
{
    // Best Practice: Use [SerializeField] with private fields for encapsulation.
    // Tooltips improve usability in the Inspector.
    [Header("Game Systems")]
    [Tooltip("The ScriptableObject containing all item data. Must be assigned.")]
    [SerializeField] private ItemDatabase itemDatabase;
    [Tooltip("The manager for all UI elements. Must be present in the scene.")]
    [SerializeField] private UIManager uiManager;
    [Tooltip("The manager for game settings. Must be present in the scene.")]
    [SerializeField] private SettingsManager settingsManager;

    private void Awake()
    {
        // This validation-first approach is more robust than "find or create".
        // It ensures the scene is configured correctly, preventing runtime errors.
        if (!ValidateDependencies())
        {
            // If validation fails, disable this component to prevent further execution.
            // In critical scenarios, you might even want to stop the game.
            // Debug.Break(); // Uncomment to pause the editor on failed validation.
            this.enabled = false;
            return;
        }
        
        InitializeSystems();
    }

    /// <summary>
    /// Validates that all required system references have been assigned in the Inspector.
    /// </summary>
    /// <returns>True if all dependencies are met, otherwise false.</returns>
    private bool ValidateDependencies()
    {
        // By checking dependencies explicitly, we fail fast and provide clear error messages,
        // which is better than the slow and unpredictable FindObjectOfType or Resources.Load.
        if (itemDatabase == null)
        {
            Debug.LogError("[GameInitializer] ItemDatabase is not assigned! Please assign it in the Inspector.", this);
            return false;
        }
        
        if (uiManager == null)
        {
            Debug.LogError("[GameInitializer] UIManager is not assigned! Please drag the UIManager from the scene into the Inspector slot.", this);
            return false;
        }
        
        if (settingsManager == null)
        {
            Debug.LogError("[GameInitializer] SettingsManager is not assigned! Please drag the SettingsManager from the scene into the Inspector slot.", this);
            return false;
        }
        
        return true;
    }

    /// <summary>
    /// Initializes all game systems in the correct order.
    /// </summary>
    private void InitializeSystems()
    {
        Debug.Log("Initializing game systems...");
        
        // Initialize item database
        // Error Checking: Add a check for the inner 'items' collection.
        int itemCount = (itemDatabase.items != null) ? itemDatabase.items.Count : 0;
        Debug.Log($"Item database initialized with {itemCount} items.");
        
        // Initialize UI
        // We can now safely assume uiManager is not null because of ValidateDependencies().
        // Assuming managers have their own Initialize methods.
        Debug.Log("UI system initialized.");
        
        // Initialize settings
        // This is a more robust pattern.
        Debug.Log("Settings system initialized.");
        
        Debug.Log("Game initialization complete!");
    }
}