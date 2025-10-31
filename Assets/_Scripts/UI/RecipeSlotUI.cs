using UnityEngine;
using UnityEngine.UI;
using System;
using BumStorane.Items;
using System.Collections.Generic;
using TMPro;

public class RecipeSlotUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private Button actionButton;

    [Header("Visuals")]
    [SerializeField] private Color canCraftColor = Color.white;
    [SerializeField] private Color cannotCraftColor = new Color(0.5f, 0.5f, 0.5f, 0.7f);

    // --- Recipe Data ---
    private Recipe _cookingRecipe;
    private CraftingRecipe _craftingRecipe;
    
    // --- Callbacks ---
    private Action<Recipe> _onCook;
    private Action<CraftingRecipe> _onCraft; // REFACTORED: Removed direct dependency on CraftingUI

    private void Awake()
    {
        if (actionButton != null)
        {
            actionButton.onClick.AddListener(OnButtonClicked);
        }
    }

    private void OnDestroy()
    {
        if (actionButton != null)
        {
            actionButton.onClick.RemoveListener(OnButtonClicked);
        }
    }

    private void OnButtonClicked()
    {
        // REFACTORED: Use callbacks for both cooking and crafting
        _onCook?.Invoke(_cookingRecipe);
        _onCraft?.Invoke(_craftingRecipe);
    }

    // --- Setup Methods ---

    public void Setup(Recipe recipe, Action<Recipe> onCookCallback)
    {
        _cookingRecipe = recipe;
        _onCook = onCookCallback;
        _craftingRecipe = null;
        _onCraft = null;

        if (nameText != null) nameText.text = recipe.RecipeName;
        if (iconImage != null)
        {
            iconImage.sprite = recipe.RecipeIcon;
            iconImage.enabled = recipe.RecipeIcon != null;
        }
        SetInteractable(true); 
    }

    // REFACTORED: Changed signature to accept a callback instead of CraftingUI instance
    public void Setup(CraftingRecipe recipe, Action<CraftingRecipe> onCraftCallback)
    {
        _craftingRecipe = recipe;
        _onCraft = onCraftCallback;
        _cookingRecipe = null;
        _onCook = null;

        if (nameText != null) nameText.text = recipe.recipeName;
        if (iconImage != null)
        {
            if (recipe.resultItem != null && recipe.resultItem.icon != null)
            {
                iconImage.sprite = recipe.resultItem.icon;
                iconImage.enabled = true;
            }
            else
            {
                iconImage.enabled = false;
            }
        }
    }

    public void UpdateDisplay(PlayerInventory inventory)
    {
        if (inventory == null || _craftingRecipe == null)
        {
            SetInteractable(false);
            return;
        }

        ItemDatabase itemDb = GameManager.Instance?.itemDatabase;
        if (itemDb == null)
        {
            Debug.LogError("RecipeSlotUI could not find an ItemDatabase via GameManager.Instance.");
            SetInteractable(false);
            return;
        }

        bool canCraft = _craftingRecipe.CanCraft(new List<ItemState>(inventory.GetItems()), itemDb);
        SetInteractable(canCraft);
    }
    
    private void SetInteractable(bool interactable)
    {
        if (actionButton != null) actionButton.interactable = interactable;
        
        Color color = interactable ? canCraftColor : cannotCraftColor;
        if (nameText != null) nameText.color = color;
        if (iconImage != null) iconImage.color = color;
    }
}
