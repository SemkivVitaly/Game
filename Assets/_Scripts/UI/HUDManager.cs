using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Enum to define all manageable UI panel types. Makes the system scalable and type-safe.
/// </summary>
public enum PanelType
{
    Interaction,
    Dialogue,
    Inventory,
    CharacterSheet,
    Quest,
    Map,
    Crafting,
    Cooking,
    Restaurant,
    Shop,
    Fishing,
    Achievement,
    Options,
    Pause,
    GameOver
}

/// <summary>
/// Manages the visibility of core HUD elements and UI panels.
/// </summary>
public class HUDManager : MonoBehaviour
{
    #region Singleton
    
    /// <summary>
    /// A robust and simple singleton pattern for Unity.
    /// </summary>
    public static HUDManager Instance { get; private set; }
    
    #endregion

    #region Fields

    [Header("Core HUD Elements")]
    [Tooltip("The parent GameObject containing all core HUD elements like health, minimap, etc.")]
    [SerializeField] private GameObject coreHudContainer;

    [Header("Panel Configuration")]
    [Tooltip("Assign all UI panels here using the PanelType enum.")]
    [SerializeField] private List<PanelMapping> panelMappings;

    // A dictionary for fast, O(1) lookup of panels by their type.
    private Dictionary<PanelType, GameObject> _panelDictionary;

    // Helper class to make the panel dictionary editable in the Inspector.
    [System.Serializable]
    private class PanelMapping
    {
        public PanelType panelType;
        public GameObject panelObject;
    }

    #endregion

    #region Unity Methods

    private void Awake()
    {
        // Enforce the singleton pattern.
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Another instance of HUDManager found. Destroying this one.");
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializePanels();
    }

    #endregion

    #region Initialization

    /// <summary>
    /// Populates the panel dictionary from the inspector list for efficient access.
    /// </summary>
    private void InitializePanels()
    {
        // Validate core HUD container reference.
        if (coreHudContainer == null)
        {
            Debug.LogError("Core HUD Container is not assigned in the HUDManager.", this);
        }

        // Convert the list of mappings into a dictionary for fast lookups.
        _panelDictionary = new Dictionary<PanelType, GameObject>();
        if (panelMappings == null || panelMappings.Count == 0)
        {
            Debug.LogWarning("No panel mappings configured in the HUDManager.", this);
            return;
        }

        foreach (var mapping in panelMappings)
        {
            if (mapping.panelObject == null)
            {
                Debug.LogError($"Panel object for '{mapping.panelType}' is not assigned in the HUDManager.", this);
                continue;
            }

            if (_panelDictionary.ContainsKey(mapping.panelType))
            {
                Debug.LogWarning($"Duplicate panel type '{mapping.panelType}' found in mappings. Ignoring duplicate.", this);
                continue;
            }
            
            _panelDictionary.Add(mapping.panelType, mapping.panelObject);
            // Ensure all panels start in a hidden state for consistency.
            mapping.panelObject.SetActive(false);
        }
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Shows or hides the main, persistent HUD elements (health, minimap, etc.).
    /// </summary>
    /// <param name="show">True to show, false to hide.</param>
    public void ShowCoreHUD(bool show)
    {
        if (coreHudContainer != null)
        {
            coreHudContainer.SetActive(show);
        }
        else
        {
            Debug.LogError("Cannot show/hide Core HUD because the container is not assigned.", this);
        }
    }

    /// <summary>
    /// Shows or hides a specific UI panel by its type.
    /// </summary>
    /// <param name="panelType">The type of panel to show or hide.</param>
    /// <param name="show">True to show, false to hide.</param>
    public void ShowPanel(PanelType panelType, bool show)
    {
        if (_panelDictionary.TryGetValue(panelType, out GameObject panel))
        {
            panel.SetActive(show);
        }
        else
        {
            Debug.LogWarning($"Attempted to show/hide a panel of type '{panelType}', but it is not registered in the HUDManager.", this);
        }
    }

    /// <summary>
    /// Toggles the visibility of a specific UI panel.
    /// </summary>
    /// <param name="panelType">The type of panel to toggle.</param>
    public void TogglePanel(PanelType panelType)
    {
        if (_panelDictionary.TryGetValue(panelType, out GameObject panel))
        {
            panel.SetActive(!panel.activeSelf);
        }
        else
        {
            Debug.LogWarning($"Attempted to toggle a panel of type '{panelType}', but it is not registered in the HUDManager.", this);
        }
    }

    /// <summary>
    /// Checks if a specific panel is currently active and visible.
    /// </summary>
    /// <param name="panelType">The panel to check.</param>
    /// <returns>True if the panel is active, false otherwise.</returns>
    public bool IsPanelActive(PanelType panelType)
    {
        if (_panelDictionary.TryGetValue(panelType, out GameObject panel))
        {
            return panel.activeSelf;
        }
        return false;
    }

    #endregion
}