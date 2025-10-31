using UnityEngine;
using System.Collections.Generic;

namespace BumStorane.Items
{
    [CreateAssetMenu(fileName = "New Crafting Recipe", menuName = "Game/Crafting Recipe")]
    public class CraftingRecipe : ScriptableObject
    {
        [System.Serializable]
        public class CraftingIngredient
        {
            public ItemSO item;
            public int quantity = 1;
        }

        [Header("Recipe Info")]
        public string recipeName = "New Recipe";
        public ItemSO resultItem;
        public int resultQuantity = 1;
        public int craftingTime = 5; // In seconds
        public int requiredCraftingSkill = 1;

        [Header("Ingredients")]
        public List<CraftingIngredient> ingredients = new List<CraftingIngredient>();

        // Check if player has required ingredients
        public bool CanCraft(List<ItemState> playerItems, ItemDatabase itemDatabase)
        {
            // Count player items
            Dictionary<int, int> itemCounts = new Dictionary<int, int>();
            foreach (var item in playerItems)
            {
                if (item.ItemID != -1)
                {
                    if (itemCounts.ContainsKey(item.ItemID))
                        itemCounts[item.ItemID] += item.StackSize;
                    else
                        itemCounts[item.ItemID] = item.StackSize;
                }
            }

            // Check if player has enough of each required ingredient
            foreach (var requiredIngredient in ingredients)
            {
                int requiredItemID = itemDatabase.GetItemID(requiredIngredient.item);
                if (requiredItemID == -1) continue;

                if (!itemCounts.ContainsKey(requiredItemID) ||
                    itemCounts[requiredItemID] < requiredIngredient.quantity)
                {
                    return false;
                }
            }

            return true;
        }
    }

    public class CraftingSystem : MonoBehaviour
    {
        [Header("Crafting Settings")]
        public List<CraftingRecipe> availableRecipes = new List<CraftingRecipe>();
        public ItemDatabase itemDatabase;

        // Craft an item using a recipe
        public bool CraftItem(CraftingRecipe recipe, PlayerInventory inventory)
        {
            if (recipe == null || inventory == null || itemDatabase == null) return false;

            PlayerSkills skills = inventory.GetComponent<PlayerSkills>();
            // Check if player has required crafting skill
            if (skills != null && skills.GetSkillLevel(SkillType.Crafting) < recipe.requiredCraftingSkill)
            {
                Debug.Log($"Insufficient crafting skill. Required: {recipe.requiredCraftingSkill}, Current: {skills.GetSkillLevel(SkillType.Crafting)}");
                return false;
            }

            // Check if player has required ingredients
            if (!recipe.CanCraft(new List<ItemState>(inventory.GetItems()), itemDatabase))
            {
                Debug.Log("Not enough ingredients to craft this recipe");
                return false;
            }

            // Remove ingredients from player inventory
            foreach (var ingredient in recipe.ingredients)
            {
                int ingredientID = itemDatabase.GetItemID(ingredient.item);
                if (ingredientID != -1)
                {
                    // TODO: Implement ingredient removal logic
                    // This would require finding and removing the specific items
                }
            }

            // Create result item
            int resultItemID = itemDatabase.GetItemID(recipe.resultItem);
            if (resultItemID != -1)
            {
                ItemState resultItem = new ItemState
                {
                    ItemID = resultItemID,
                    StackSize = recipe.resultQuantity,
                    Durability = 100f,
                    Cleanliness = 100f,
                    Freshness = 100f
                };

                // Add result to player inventory
                inventory.AddItemServerRpc(resultItem);

                Debug.Log($"Crafted {recipe.resultItem.itemName} x{recipe.resultQuantity}");
                return true;
            }

            return false;
        }

        // Get list of recipes that player can currently craft
        public List<CraftingRecipe> GetAvailableRecipes(PlayerInventory inventory)
        {
            List<CraftingRecipe> available = new List<CraftingRecipe>();

            if (inventory == null || itemDatabase == null) return available;
            
            PlayerSkills skills = inventory.GetComponent<PlayerSkills>();
            List<ItemState> playerItems = new List<ItemState>(inventory.GetItems());

            foreach (var recipe in availableRecipes)
            {
                // Check skill requirement
                if (skills != null && skills.GetSkillLevel(SkillType.Crafting) < recipe.requiredCraftingSkill)
                    continue;

                // Check ingredients
                if (recipe.CanCraft(playerItems, itemDatabase))
                {
                    available.Add(recipe);
                }
            }

            return available;
        }
    }
}
