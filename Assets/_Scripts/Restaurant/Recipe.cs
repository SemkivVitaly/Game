using UnityEngine;
using System.Collections.Generic;
using BumStorane.Items;
#if UNITY_EDITOR
using System.Linq;
#endif

/// <summary>
/// A ScriptableObject that defines a recipe for crafting or cooking.
/// Contains information about ingredients, result, and crafting parameters.
/// </summary>
[CreateAssetMenu(fileName = "New Recipe", menuName = "Game/Recipe")]
public class Recipe : ScriptableObject
{
    /// <summary>
    /// Represents a single required ingredient for a recipe, specifying the item and quantity.
    /// </summary>
    [System.Serializable]
    public class RecipeIngredient
    {
        [Tooltip("The required item for this ingredient slot.")]
        public ItemSO item;
        
        [Tooltip("The quantity of the item required.")]
        [Min(1)]
        public int quantity = 1;
    }

    // --- Constants for Quality Calculation ---
    private const float MAX_FRESHNESS = 100.0f;
    private const float MIN_SKILL_MODIFIER = 0.5f;
    private const float MAX_SKILL_MODIFIER = 1.5f;
    private const float MAX_SKILL_LEVEL = 100.0f;

    [Header("Recipe Info")]
    [SerializeField]
    [Tooltip("The display name of the recipe.")]
    private string recipeName = "New Recipe";
    public string RecipeName => recipeName;

    [SerializeField]
    [Tooltip("The item produced by this recipe.")]
    private ItemSO resultItem;
    public ItemSO ResultItem => resultItem;

    [SerializeField]
    [Tooltip("The icon to display in UI elements for this recipe.")]
    private Sprite recipeIcon;
    public Sprite RecipeIcon => recipeIcon;

    [SerializeField]
    [Tooltip("The base time in seconds required to cook/craft this recipe.")]
    [Min(0)]
    private int cookingTime = 5;
    public int CookingTime => cookingTime;

    [SerializeField]
    [Tooltip("The minimum skill level required to attempt this recipe.")]
    [Min(0)]
    private int requiredSkillLevel = 1;
    public int RequiredSkillLevel => requiredSkillLevel;

    [Header("Ingredients")]
    [SerializeField]
    private List<RecipeIngredient> ingredients = new List<RecipeIngredient>();
    public IReadOnlyList<RecipeIngredient> Ingredients => ingredients;

    [Header("Result Quality Modifiers")]
    [SerializeField]
    [Tooltip("The starting quality of the resulting item before modifiers are applied.")]
    [Range(0f, 1f)]
    private float baseQuality = 0.5f;
    public float BaseQuality => baseQuality;

    [SerializeField]
    [Tooltip("If true, the quality of the ingredients will affect the result's quality.")]
    private bool affectedByIngredientQuality = true;
    public bool AffectedByIngredientQuality => affectedByIngredientQuality;

    [SerializeField]
    [Tooltip("If true, the player's cooking skill will affect the result's quality.")]
    private bool affectedByCookingSkill = true;
    public bool AffectedByCookingSkill => affectedByCookingSkill;

#if UNITY_EDITOR
    /// <summary>
    /// Editor-only method to validate data and help designers avoid mistakes.
    /// </summary>
    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(recipeName))
        {
            recipeName = this.name;
        }

        if (resultItem == null)
        {
            Debug.LogWarning($"Recipe '{this.name}' does not have a Result Item assigned.", this);
        }

        if (ingredients == null || ingredients.Count == 0)
        {
            Debug.LogWarning($"Recipe '{this.name}' has no ingredients.", this);
            return;
        }

        // Use a HashSet for efficient detection of duplicate ingredients.
        var uniqueIngredients = new HashSet<ItemSO>();
        for (int i = 0; i < ingredients.Count; i++)
        {
            var ingredient = ingredients[i];
            if (ingredient.item == null)
            {
                Debug.LogWarning($"Recipe '{this.name}' has a null Item in its ingredients list at index {i}.", this);
                continue;
            }

            if (!uniqueIngredients.Add(ingredient.item))
            {
                Debug.LogError($"Recipe '{this.name}' has a duplicate ingredient: '{ingredient.item.name}'. Each ingredient should be unique.", this);
            }
        }
    }
#endif

    /// <summary>
    /// Checks if an inventory has the required ingredients for this recipe.
    /// </summary>
    /// <param name="inventory">The inventory system to check against.</param>
    /// <returns>True if all ingredients are present in sufficient quantities, otherwise false.</returns>
    public bool CanCraft(IInventory inventory)
    {
        if (inventory == null)
        {
            Debug.LogError("Inventory is null. Cannot check if recipe can be crafted.");
            return false;
        }

        foreach (var requiredIngredient in ingredients)
        {
            if (requiredIngredient.item == null)
            {
                Debug.LogWarning($"Recipe '{recipeName}' has an unassigned ingredient and cannot be crafted.");
                return false;
            }

            // This assumes the inventory has an efficient way to get item counts (e.g., a Dictionary).
            if (inventory.GetItemCount(requiredIngredient.item) < requiredIngredient.quantity)
            {
                return false; // Player is missing this ingredient.
            }
        }

        return true; // All ingredients were found.
    }

    /// <summary>
    /// Calculates the quality of the resulting item based on pre-calculated ingredient freshness and player skill.
    /// This decouples the Recipe data from runtime ItemState instances, improving robustness.
    /// </summary>
    /// <param name="averageIngredientFreshness">The average freshness (0-100) of the specific ingredients being consumed.</param>
    /// <param name="playerSkillLevel">The relevant skill level of the player.</param>
    /// <returns>A quality value, clamped between 0 and 1.</returns>
    public float CalculateQuality(float averageIngredientFreshness, int playerSkillLevel)
    {
        float quality = baseQuality;

        // --- Ingredient Quality Modifier ---
        if (affectedByIngredientQuality)
        {
            float ingredientModifier = Mathf.Clamp01(averageIngredientFreshness / MAX_FRESHNESS);
            quality *= ingredientModifier;
        }

        // --- Cooking Skill Modifier ---
        if (affectedByCookingSkill)
        {
            float skillT = Mathf.Clamp01(playerSkillLevel / MAX_SKILL_LEVEL);
            float skillModifier = Mathf.Lerp(MIN_SKILL_MODIFIER, MAX_SKILL_MODIFIER, skillT);
            quality *= skillModifier;
        }

        return Mathf.Clamp01(quality);
    }
}

/// <summary>
/// A simple interface for an inventory system, used by the Recipe to check for ingredients.
/// This allows the Recipe to be decoupled from a concrete PlayerInventory implementation.
/// </summary>
public interface IInventory
{
    int GetItemCount(ItemSO item);
}