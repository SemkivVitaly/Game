using UnityEngine;
using System.Collections.Generic;
using BumStorane.Items;

/// <summary>
/// Manages the user interface for the crafting system.
/// Handles displaying recipes and processing craft requests from the UI.
/// </summary>
public class CraftingUI : MonoBehaviour 
{
    // By using [SerializeField] with private fields, we achieve encapsulation
    // while still allowing assignment from the Unity Inspector.
    [Header("UI References")]
    [SerializeField] private GameObject craftingPanel;
    [SerializeField] private Transform recipeContainer;
    [SerializeField] private GameObject recipeSlotPrefab;
    
    [Header("System References")]
    [SerializeField] private CraftingSystem craftingSystem;
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private ItemDatabase itemDatabase;
    
    // ItemDatabase might not be needed here if RecipeSlotUI handles its own item icons.
    // Using a list for pooling UI elements instead of destroying/instantiating them constantly.
    private readonly List<RecipeSlotUI> _recipeSlots = new List<RecipeSlotUI>();
    private UIManager _uiManager;

    private void Awake() 
    {
        // Automatically find singleton instances instead of requiring manual assignment.
        _uiManager = UIManager.Instance;
        
        // Validate critical dependencies to fail early and provide clear error messages.
        if (craftingSystem == null) Debug.LogError("CraftingSystem reference is not set in CraftingUI.", this);
        if (playerInventory == null) Debug.LogError("PlayerInventory reference is not set in CraftingUI.", this);
        if (craftingPanel == null) Debug.LogError("CraftingPanel reference is not set in CraftingUI.", this);
        if (recipeContainer == null) Debug.LogError("RecipeContainer reference is not set in CraftingUI.", this);
        if (recipeSlotPrefab == null) Debug.LogError("RecipeSlotPrefab reference is not set in CraftingUI.", this);
    }

    private void Start() 
    {
        InitializeRecipeSlots();
        // Start with the panel hidden.
        craftingPanel.SetActive(false);
    }

    #region Public UI Control Methods
    /// <summary>
    /// Toggles the visibility of the crafting panel.
    /// </summary>
    public void ToggleCrafting() 
    {
        bool isActive = !craftingPanel.activeSelf;
        craftingPanel.SetActive(isActive);
        // Refresh the UI state every time it's shown.
        if (isActive) 
        {
            UpdateAllRecipeSlots();
        }
    }

    /// <summary>
    /// Processes a request to craft a specific item.
    /// This is called by RecipeSlotUI instances.
    /// </summary>
    /// <param name="recipe">The recipe to be crafted.</param>
    public void AttemptToCraftItem(CraftingRecipe recipe) 
    {
        // OPTIMIZATION: Removed redundant null checks for systems already validated in Awake.
        // The recipe object itself should be validated.
        if (recipe == null) 
        {
            Debug.LogError("Attempted to craft a null recipe.");
            return;
        }

        bool success = craftingSystem.CraftItem(recipe, playerInventory);
        if (success) 
        {
            Debug.Log($"Successfully crafted item: {recipe.recipeName}");

            if (playerInventory != null && playerInventory.TryGetComponent<PlayerSkills>(out var playerSkills))
            {
                playerSkills.AddExperienceServerRpc(SkillType.Crafting, 10);
            }
            
            // After a successful craft, inventory has changed, so update all slots.
            UpdateAllRecipeSlots();
        }
        else 
        {
            Debug.LogWarning($"Failed to craft item: {recipe.recipeName}. Not enough materials.");
            _uiManager?.ShowNotification("Crafting Failed", "You don't have the required materials.");
        }
    }
    #endregion

    /// <summary>
    /// Populates the UI with slots for each available crafting recipe using an object pooling strategy.
    /// </summary>
    private void InitializeRecipeSlots() 
    {
        // PERFORMANCE: No ToArray() call, iterate directly on the list.
        List<CraftingRecipe> availableRecipes = craftingSystem.availableRecipes;
        
        for (int i = 0; i < availableRecipes.Count; i++) 
        {
            RecipeSlotUI slot;
            if (i < _recipeSlots.Count) 
            {
                // Reuse an existing slot from the pool.
                slot = _recipeSlots[i];
            }
            else 
            {
                // Instantiate a new slot if the pool is not large enough.
                GameObject slotObject = Instantiate(recipeSlotPrefab, recipeContainer);
                slot = slotObject.GetComponent<RecipeSlotUI>();
                if (slot == null) 
                {
                    Debug.LogError("RecipeSlotPrefab is missing the RecipeSlotUI component.", recipeSlotPrefab);
                    continue; // Skip this iteration
                }
                _recipeSlots.Add(slot);
            }
            
            // BEST PRACTICE: Pass the recipe object directly, not an index.
            slot.Setup(availableRecipes[i], AttemptToCraftItem);
            slot.gameObject.SetActive(true);
        }
        
        // Disable any extra pooled slots that are not currently needed.
        for (int i = availableRecipes.Count; i < _recipeSlots.Count; i++) 
        {
            _recipeSlots[i].gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Updates the display of all recipe slots, for example, to show which are craftable.
    /// </summary>
    private void UpdateAllRecipeSlots() 
    {
        // Now that the logic is moved into RecipeSlotUI, this becomes a simple loop.
        foreach (RecipeSlotUI slot in _recipeSlots) 
        {
            // Only update active slots.
            if (slot.gameObject.activeSelf) 
            {
                // Each slot is responsible for updating its own state.
                // This could check against player inventory.
                slot.UpdateDisplay(playerInventory);
            }
        }
    }
    
    public void ShowCrafting()
    {
        craftingPanel?.SetActive(true);
        UpdateAllRecipeSlots();
    }
    
    public void HideCrafting()
    {
        craftingPanel?.SetActive(false);
    }
}
