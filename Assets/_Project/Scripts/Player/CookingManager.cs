using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;
using System.Collections;

// Тип приготовления
public enum CookingMethod
{
    Cut,          // Нарезка
    Mix,          // Перемешивание
    Fry,         // Жарка
    Boil,         // Варка
    Bake,         // Выпечка
    Grill         // Гриль
}

// Ингредиент для рецепта
[System.Serializable]
public struct RecipeIngredient
{
    public int itemId;
    public int amount;
    public Freshness requiredFreshness;
}

// Рецепт блюда
[System.Serializable]
public struct Recipe
{
    public int id;
    public string name;
    public List<RecipeIngredient> ingredients;
    public List<CookingMethod> requiredMethods;
    public int requiredCookingSkill;
    public int requiredCuttingSkill;
    public int requiredMixingSkill;
    public ItemRarity rarity;
    public int experienceGain;
}

// Управляет системой приготовления еды
public class CookingManager : NetworkBehaviour
{
    [SerializeField] private CharacterStats characterStats;
    [SerializeField] private SkillManager skillManager;
    [SerializeField] private InventoryManager inventoryManager;
    
    // База данных рецептов
    private Dictionary<int, Recipe> recipeDatabase = new Dictionary<int, Recipe>();
    
    // Состояние приготовления
    private List<InventorySlot> currentIngredients = new List<InventorySlot>();
    private List<CookingMethod> appliedMethods = new List<CookingMethod>();
    
    private void Start()
    {
        if (characterStats == null)
        {
            characterStats = GetComponent<CharacterStats>();
        }
        
        if (skillManager == null)
        {
            skillManager = GetComponent<SkillManager>();
        }
        
        if (inventoryManager == null)
        {
            inventoryManager = GetComponent<InventoryManager>();
        }
        
        InitializeRecipes();
    }
    
    private void InitializeRecipes()
    {
        // Пример рецепта: Сэндвич
        recipeDatabase.Add(1, new Recipe
        {
            id = 1,
            name = "Sandwich",
            ingredients = new List<RecipeIngredient>
            {
                new RecipeIngredient { itemId = 10, amount = 2, requiredFreshness = Freshness.Fresh }, // Хлеб
                new RecipeIngredient { itemId = 11, amount = 1, requiredFreshness = Freshness.Fresh }  // Мясо
            },
            requiredMethods = new List<CookingMethod> { CookingMethod.Cut },
            requiredCookingSkill = 1,
            requiredCuttingSkill = 1,
            requiredMixingSkill = 1,
            rarity = ItemRarity.Common,
            experienceGain = 10
        });
        
        // Пример рецепта: Жареная рыба
        recipeDatabase.Add(2, new Recipe
        {
            id = 2,
            name = "Fried Fish",
            ingredients = new List<RecipeIngredient>
            {
                new RecipeIngredient { itemId = 20, amount = 1, requiredFreshness = Freshness.Fresh }, // Рыба
                new RecipeIngredient { itemId = 21, amount = 1, requiredFreshness = Freshness.Fresh }  // Масло
            },
            requiredMethods = new List<CookingMethod> { CookingMethod.Fry },
            requiredCookingSkill = 3,
            requiredCuttingSkill = 1,
            requiredMixingSkill = 1,
            rarity = ItemRarity.Rare,
            experienceGain = 25
        });
    }
    
    // Добавить ингредиент в процесс приготовления
    public void AddIngredient(InventorySlot ingredient)
    {
        currentIngredients.Add(ingredient);
    }
    
    // Применить метод приготовления
    public void ApplyCookingMethod(CookingMethod method)
    {
        appliedMethods.Add(method);
        
        // Применяем бонусы от навыков
        switch (method)
        {
            case CookingMethod.Cut:
                if (skillManager != null)
                {
                    // Бонус к качеству нарезки от навыка
                    float cuttingBonus = skillManager.GetCuttingSpeedMultiplier();
                    // В реальной реализации здесь будет логика улучшения качества
                }
                break;
                
            case CookingMethod.Mix:
                if (skillManager != null)
                {
                    // Бонус к качеству перемешивания от навыка
                    float mixingBonus = skillManager.GetMixingSpeedMultiplier();
                    // В реальной реализации здесь будет логика улучшения качества
                }
                break;
        }
    }
    
    // Завершить приготовление и создать блюдо
    public InventorySlot FinishCooking()
    {
        // Проверяем, соответствует ли комбинация ингредиентов какому-либо рецепту
        Recipe matchedRecipe = FindMatchingRecipe();
        
        if (matchedRecipe.id != -1)
        {
            // Проверяем навыки
            if (characterStats.CookingSkill.Value >= matchedRecipe.requiredCookingSkill &&
                characterStats.CuttingSkill.Value >= matchedRecipe.requiredCuttingSkill &&
                characterStats.MixingSkill.Value >= matchedRecipe.requiredMixingSkill)
            {
                // Проверяем методы приготовления
                if (CheckRequiredMethods(matchedRecipe))
                {
                    // Создаем блюдо
                    ItemRarity finalRarity = CalculateFinalRarity(matchedRecipe);
                    
                    InventorySlot result = new InventorySlot
                    {
                        ItemID = matchedRecipe.id + 1000, // Базовый ID для блюд
                        Amount = 1,
                        ItemType = ItemType.Food,
                        Rarity = finalRarity,
                        Freshness = Freshness.Fresh,
                        Durability = 100,
                        MaxDurability = 100,
                        Cleanliness = 100,
                        MaxCleanliness = 100
                    };
                    
                    // Даем опыт
                    if (characterStats != null && NetworkManager.Singleton.IsServer)
                    {
                        characterStats.AddExperienceServerRpc(matchedRecipe.experienceGain);
                    }
                    
                    // Улучшаем навыки
                    ImproveSkills(matchedRecipe);
                    
                    // Очищаем состояние приготовления
                    ClearCookingState();
                    
                    return result;
                }
            }
        }
        
        // Если рецепт не найден или требования не выполнены, создаем испорченную еду
        InventorySlot spoiledFood = new InventorySlot
        {
            ItemID = 9999, // ID испорченной еды
            Amount = 1,
            ItemType = ItemType.Food,
            Rarity = ItemRarity.Common,
            Freshness = Freshness.Spoiled,
            Durability = 100,
            MaxDurability = 100,
            Cleanliness = 100,
            MaxCleanliness = 100
        };
        
        ClearCookingState();
        return spoiledFood;
    }
    
    private Recipe FindMatchingRecipe()
    {
        foreach (var recipe in recipeDatabase.Values)
        {
            if (CheckIngredientsMatch(recipe))
            {
                return recipe;
            }
        }
        
        return new Recipe { id = -1 }; // Не найден
    }
    
    private bool CheckIngredientsMatch(Recipe recipe)
    {
        // Создаем копию списка ингредиентов для отслеживания использованных
        List<RecipeIngredient> requiredIngredients = new List<RecipeIngredient>(recipe.ingredients);
        List<InventorySlot> usedIngredients = new List<InventorySlot>();
        
        // Проверяем каждый ингредиент в рецепте
        foreach (var requiredIngredient in recipe.ingredients)
        {
            bool found = false;
            
            // Ищем подходящий ингредиент
            for (int i = 0; i < currentIngredients.Count; i++)
            {
                var ingredient = currentIngredients[i];
                
                // Проверяем ID и свежесть
                if (ingredient.ItemID == requiredIngredient.itemId && 
                    ingredient.Freshness >= requiredIngredient.requiredFreshness &&
                    !usedIngredients.Contains(ingredient))
                {
                    found = true;
                    usedIngredients.Add(ingredient);
                    break;
                }
            }
            
            if (!found) return false;
        }
        
        return true;
    }
    
    private bool CheckRequiredMethods(Recipe recipe)
    {
        foreach (var requiredMethod in recipe.requiredMethods)
        {
            if (!appliedMethods.Contains(requiredMethod))
            {
                return false;
            }
        }
        return true;
    }
    
    private ItemRarity CalculateFinalRarity(Recipe baseRecipe)
    {
        ItemRarity rarity = baseRecipe.rarity;
        
        // Бонусы от навыков могут повысить редкость
        int skillBonus = 0;
        if (characterStats != null)
        {
            skillBonus = (characterStats.CookingSkill.Value + 
                         characterStats.CuttingSkill.Value + 
                         characterStats.MixingSkill.Value) / 3;
        }
        
        // Бонусы от инструментов
        int toolBonus = 0; // В реальной реализации здесь будет проверка инструментов
        
        // Бонусы от свежести ингредиентов
        int freshnessBonus = 0;
        foreach (var ingredient in currentIngredients)
        {
            if (ingredient.Freshness == Freshness.Fresh) freshnessBonus += 1;
        }
        
        int totalBonus = skillBonus + toolBonus + freshnessBonus;
        
        // Повышаем редкость в зависимости от бонусов
        if (totalBonus >= 15 && rarity == ItemRarity.Common) rarity = ItemRarity.Rare;
        if (totalBonus >= 25 && rarity == ItemRarity.Rare) rarity = ItemRarity.Legendary;
        
        return rarity;
    }
    
    private void ImproveSkills(Recipe recipe)
    {
        if (!NetworkManager.Singleton.IsServer) return;
        
        // Улучшаем соответствующие навыки
        foreach (var method in recipe.requiredMethods)
        {
            switch (method)
            {
                case CookingMethod.Cut:
                    // В реальной реализации здесь будет более сложная логика
                    if (Random.value > 0.7f) // 30% шанс улучшения
                    {
                        characterStats.CuttingSkill.Value++;
                    }
                    break;
                    
                case CookingMethod.Mix:
                    if (Random.value > 0.7f) // 30% шанс улучшения
                    {
                        characterStats.MixingSkill.Value++;
                    }
                    break;
                    
                default:
                    if (Random.value > 0.7f) // 30% шанс улучшения
                    {
                        characterStats.CookingSkill.Value++;
                    }
                    break;
            }
        }
    }
    
    private void ClearCookingState()
    {
        currentIngredients.Clear();
        appliedMethods.Clear();
    }
    
    // Получить все доступные рецепты
    public List<Recipe> GetAvailableRecipes()
    {
        List<Recipe> available = new List<Recipe>();
        
        foreach (var recipe in recipeDatabase.Values)
        {
            // Проверяем, доступен ли рецепт (зависит от уровня и разблокированных способностей)
            if (characterStats != null && 
                characterStats.Level.Value >= recipe.requiredCookingSkill)
            {
                available.Add(recipe);
            }
        }
        
        return available;
    }
    
    // Проверить, может ли игрок приготовить определенное блюдо
    public bool CanCookRecipe(int recipeId)
    {
        if (!recipeDatabase.ContainsKey(recipeId)) return false;
        
        var recipe = recipeDatabase[recipeId];
        
        // Проверяем навыки
        if (characterStats == null) return false;
        
        if (characterStats.CookingSkill.Value < recipe.requiredCookingSkill ||
            characterStats.CuttingSkill.Value < recipe.requiredCuttingSkill ||
            characterStats.MixingSkill.Value < recipe.requiredMixingSkill)
        {
            return false;
        }
        
        // Проверяем наличие ингредиентов
        if (!HasRequiredIngredients(recipe))
        {
            return false;
        }
        
        return true;
    }
    
    private bool HasRequiredIngredients(Recipe recipe)
    {
        foreach (var requiredIngredient in recipe.ingredients)
        {
            if (inventoryManager == null) return false;
            
            int itemCount = inventoryManager.GetItemCount(requiredIngredient.itemId);
            if (itemCount < requiredIngredient.amount)
            {
                return false;
            }
        }
        return true;
    }
}