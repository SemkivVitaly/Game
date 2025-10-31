using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class CookingUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject cookingPanel;
    [SerializeField] private Transform recipeContainer;
    [SerializeField] private GameObject recipeSlotPrefab;
    
    [Header("System References")]
    [SerializeField] private CookingStation cookingStation;
    [SerializeField] private PlayerInventory playerInventory;
    // 'itemDatabase' is kept for completeness, though unused in this logic
    [SerializeField] private ItemDatabase itemDatabase;
    
    // Object pool for UI slots to prevent expensive Instantiate/Destroy calls
    private readonly List<RecipeSlotUI> recipeSlotPool = new List<RecipeSlotUI>();
    
    private void Awake()
    {
        // A robust check to ensure all dependencies are assigned in the Inspector
        if (cookingPanel == null || recipeContainer == null || recipeSlotPrefab == null || cookingStation == null || playerInventory == null)
        {
            Debug.LogError("CookingUI is missing one or more required references! Disabling script.", this);
            enabled = false;
            return;
        }
    }
    
    private void Start()
    {
        // Initially hide the panel
        cookingPanel.SetActive(false);
    }
    
    /// <summary>
    /// Refreshes the entire cooking UI based on the current available recipes.
    /// Uses object pooling for performance.
    /// </summary>
    private void RefreshUI()
    {
        if (cookingStation.availableRecipes == null) return;
        int requiredSlots = cookingStation.availableRecipes.Count;
        
        // Ensure the pool has enough slots, creating new ones only when necessary
        while (recipeSlotPool.Count < requiredSlots)
        {
            CreateNewSlotInPool();
        }
        
        // Setup active slots and disable unused ones
        for (int i = 0; i < recipeSlotPool.Count; i++)
        {
            if (i < requiredSlots)
            {
                // Activate and set up the slot with the correct recipe
                recipeSlotPool[i].gameObject.SetActive(true);
                // Pass the actual Recipe object, not a brittle index
                recipeSlotPool[i].Setup(cookingStation.availableRecipes[i], OnAttemptToCook);
            }
            else
            {
                // Deactivate surplus slots instead of destroying them
                recipeSlotPool[i].gameObject.SetActive(false);
            }
        }
    }
    
    private RecipeSlotUI CreateNewSlotInPool()
    {
        GameObject slotObject = Instantiate(recipeSlotPrefab, recipeContainer);
        RecipeSlotUI slotUI = slotObject.GetComponent<RecipeSlotUI>();
        if (slotUI == null)
        {
            Debug.LogError("recipeSlotPrefab is missing the RecipeSlotUI component!", recipeSlotPrefab);
            // Destroy the malformed object and return null to prevent further errors
            Destroy(slotObject);
            return null;
        }
        recipeSlotPool.Add(slotUI);
        return slotUI;
    }
    
    /// <summary>
    /// Callback method invoked by a RecipeSlotUI when it is clicked.
    /// </summary>
    /// <param name="recipeToCook">The specific recipe instance to cook.</param>
    private void OnAttemptToCook(Recipe recipeToCook)
    {
        if (recipeToCook == null)
        {
            Debug.LogWarning("Attempted to cook a null recipe.");
            return;
        }
        
        // The core cooking logic
        cookingStation.StartCooking(recipeToCook, playerInventory);
        
        // Use a conditional compilation attribute to avoid including debug logs in production builds
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        Debug.Log($"Attempting to cook item from recipe: {recipeToCook.recipeName}");
#endif
        
        // After cooking, the inventory has changed, so refresh the UI
        // to reflect what is now craftable.
        RefreshUI();
    }
    
    #region Public UI Control Methods
    public void Show()
    {
        cookingPanel.SetActive(true);
        RefreshUI(); // Refresh the UI every time it's shown to ensure it's up-to-date
    }
    
    public void Hide()
    {
        cookingPanel.SetActive(false);
    }
    
    public void Toggle()
    {
        // Concise and readable way to toggle the panel's active state
        bool isActive = !cookingPanel.activeSelf;
        cookingPanel.SetActive(isActive);
        if (isActive)
        {
            RefreshUI();
        }
    }
    #endregion
}