using UnityEngine;
using System.Collections.Generic;
using System;

public enum RestaurantLevel
{
    SmallShack = 1,
    MediumBuilding = 2,
    LargeRestaurant = 3,
    MegaRestaurant = 4
}

[System.Serializable]
public class RestaurantData
{
    public string restaurantName = "My Restaurant";
    public RestaurantLevel level = RestaurantLevel.SmallShack;
    public int reputation = 0;
    public int money = 1000; // Changed to int for consistency
    public List<int> ownedUpgrades = new List<int>();
    public List<int> availableRecipes = new List<int>();
    
    // Added daily stats
    public int servedCustomersToday = 0;
    public float dailyIncome = 0f;
    public int customerSatisfaction = 50; // Scale of 0-100
}

public class RestaurantManager : MonoBehaviour
{
    #region Singleton
    private static RestaurantManager _instance;
    public static RestaurantManager Instance 
    { 
        get { return _instance; } 
    }
    
    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion
    
    [Header("Restaurant Data")]
    [SerializeField] private RestaurantData restaurantData = new RestaurantData();
    
    [Header("Configuration")]
    [SerializeField] private int baseUpgradeCost = 1000;
    
    // Events for UI updates
    public event System.Action<int> OnMoneyChanged;
    public event System.Action<int> OnReputationChanged;
    public event System.Action<RestaurantLevel> OnLevelChanged;
    public event System.Action<int> OnCustomerSatisfactionChanged;
    
    // Public properties for UI access
    public string RestaurantName => restaurantData.restaurantName;
    public RestaurantLevel Level => restaurantData.level;
    public int Money => restaurantData.money;
    public int Reputation => restaurantData.reputation;
    public int ServedCustomersToday => restaurantData.servedCustomersToday;
    public float DailyIncome => restaurantData.dailyIncome;
    public int CustomerSatisfaction => restaurantData.customerSatisfaction;
    
    private void Start()
    {
        InitializeRestaurant();
    }
    
    private void InitializeRestaurant()
    {
        Debug.Log($"Initializing restaurant: {restaurantData.restaurantName}");
        Debug.Log($"Level: {restaurantData.level}, Money: ${restaurantData.money}");
        
        // Add some starting recipes
        if (restaurantData.availableRecipes.Count == 0)
        {
            restaurantData.availableRecipes.Add(0); // Basic recipe
            restaurantData.availableRecipes.Add(1); // Simple recipe
        }
    }
    
    // Restaurant management methods
    public void UpgradeRestaurant()
    {
        int cost = GetUpgradeCost();
        if (restaurantData.money >= cost)
        {
            SpendMoney(cost);
            
            // Safely increment level to avoid invalid enum values
            if (restaurantData.level < RestaurantLevel.MegaRestaurant)
            {
                restaurantData.level = (RestaurantLevel)((int)restaurantData.level + 1);
                OnLevelChanged?.Invoke(restaurantData.level);
                Debug.Log($"Restaurant upgraded to level {restaurantData.level}");
            }
        }
        else
        {
            Debug.LogWarning("Not enough money to upgrade restaurant!");
        }
    }
    
    public void AddReputation(int amount)
    {
        if (amount <= 0) return;
        
        restaurantData.reputation += amount;
        OnReputationChanged?.Invoke(restaurantData.reputation);
        Debug.Log($"Reputation increased by {amount}. Total: {restaurantData.reputation}");
    }
    
    public void AddMoney(int amount)
    {
        if (amount <= 0) return;
        
        restaurantData.money += amount;
        OnMoneyChanged?.Invoke(restaurantData.money);
        Debug.Log($"Money increased by ${amount}. Total: ${restaurantData.money}");
    }
    
    public bool SpendMoney(int amount)
    {
        if (amount <= 0) return false;
        
        if (restaurantData.money >= amount)
        {
            restaurantData.money -= amount;
            OnMoneyChanged?.Invoke(restaurantData.money);
            Debug.Log($"Spent ${amount}. Remaining: ${restaurantData.money}");
            return true;
        }
        else
        {
            Debug.LogWarning("Not enough money!");
            return false;
        }
    }
    
    // Level management
    public void LevelUp()
    {
        if (restaurantData.level < RestaurantLevel.MegaRestaurant)
        {
            restaurantData.level = (RestaurantLevel)((int)restaurantData.level + 1);
            OnLevelChanged?.Invoke(restaurantData.level);
            Debug.Log($"Restaurant leveled up to level {restaurantData.level}");
        }
    }
    
    // Customer management
    public void AddCustomer()
    {
        restaurantData.servedCustomersToday++;
        Debug.Log($"Customer added. Daily customers: {restaurantData.servedCustomersToday}");
    }
    
    public void AddDailyIncome(float amount)
    {
        if (amount <= 0) return;
        
        restaurantData.dailyIncome += amount;
        AddMoney(Mathf.RoundToInt(amount)); // Also add to total money
        Debug.Log($"Daily income increased by ${amount}. Total daily income: ${restaurantData.dailyIncome}");
    }
    
    public void AddCustomerSatisfaction(int amount)
    {
        if (amount == 0) return;
        
        restaurantData.customerSatisfaction += amount;
        // Clamp between 0 and 100
        restaurantData.customerSatisfaction = Mathf.Clamp(restaurantData.customerSatisfaction, 0, 100);
        OnCustomerSatisfactionChanged?.Invoke(restaurantData.customerSatisfaction);
        Debug.Log($"Customer satisfaction changed by {amount}. Current satisfaction: {restaurantData.customerSatisfaction}/100");
    }
    
    // Daily reset
    public void ResetDailyStats()
    {
        restaurantData.servedCustomersToday = 0;
        restaurantData.dailyIncome = 0f;
        Debug.Log("Daily statistics reset");
    }
    
    // Utility methods
    public int GetUpgradeCost()
    {
        return baseUpgradeCost * (int)restaurantData.level;
    }
    
    public bool CanUpgrade()
    {
        return restaurantData.level < RestaurantLevel.MegaRestaurant && 
               restaurantData.money >= GetUpgradeCost();
    }
    
    public bool IsMaxLevel()
    {
        return restaurantData.level >= RestaurantLevel.MegaRestaurant;
    }
    
    public string GetRestaurantLevelString()
    {
        switch (restaurantData.level)
        {
            case RestaurantLevel.SmallShack: return "Small Shack";
            case RestaurantLevel.MediumBuilding: return "Medium Building";
            case RestaurantLevel.LargeRestaurant: return "Large Restaurant";
            case RestaurantLevel.MegaRestaurant: return "Mega Restaurant";
            default: return "Unknown";
        }
    }
}