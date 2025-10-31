using UnityEngine;
using System.Collections.Generic;
using BumStorane.Items;

public class GameEventManager : MonoBehaviour
{
    private static GameEventManager _instance;
    
    public static GameEventManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameEventManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("GameEventManager");
                    _instance = go.AddComponent<GameEventManager>();
                }
            }
            return _instance;
        }
    }
    
    // Game events
    public delegate void OnItemPickedUp(ItemSO item);
    public static event OnItemPickedUp onItemPickedUp;
    
    public delegate void OnItemConsumed(ItemSO item);
    public static event OnItemConsumed onItemConsumed;
    
    public delegate void OnItemCrafted(CraftingRecipe recipe);
    public static event OnItemCrafted onItemCrafted;
    
    public delegate void OnMealCooked(Recipe recipe);
    public static event OnMealCooked onMealCooked;
    
    public delegate void OnPlayerLevelUp(int newLevel);
    public static event OnPlayerLevelUp onPlayerLevelUp;
    
    public delegate void OnQuestStarted(Quest quest);
    public static event OnQuestStarted onQuestStarted;
    
    public delegate void OnQuestCompleted(Quest quest);
    public static event OnQuestCompleted onQuestCompleted;
    
    public delegate void OnAchievementUnlocked(AchievementStatus achievement);
    public static event OnAchievementUnlocked onAchievementUnlocked;
    
    // Fixed reference to WeatherType enum
    public delegate void OnWeatherChanged(WeatherType weather);
    public static event OnWeatherChanged onWeatherChanged;
    
    public delegate void OnDayChanged(bool isDay);
    public static event OnDayChanged onDayChanged;
    
    public delegate void OnCustomerServed();
    public static event OnCustomerServed onCustomerServed;
    
    public delegate void OnMoneyChanged(float newAmount);
    public static event OnMoneyChanged onMoneyChanged;
    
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
    
    // Event triggering methods
    public static void TriggerItemPickedUp(ItemSO item)
    {
        onItemPickedUp?.Invoke(item);
    }
    
    public static void TriggerItemConsumed(ItemSO item)
    {
        onItemConsumed?.Invoke(item);
    }
    
    public static void TriggerItemCrafted(CraftingRecipe recipe)
    {
        onItemCrafted?.Invoke(recipe);
    }
    
    public static void TriggerMealCooked(Recipe recipe)
    {
        onMealCooked?.Invoke(recipe);
    }
    
    public static void TriggerPlayerLevelUp(int newLevel)
    {
        onPlayerLevelUp?.Invoke(newLevel);
    }
    
    public static void TriggerQuestStarted(Quest quest)
    {
        onQuestStarted?.Invoke(quest);
    }
    
    public static void TriggerQuestCompleted(Quest quest)
    {
        onQuestCompleted?.Invoke(quest);
    }
    
    public static void TriggerAchievementUnlocked(AchievementStatus achievement)
    {
        onAchievementUnlocked?.Invoke(achievement);
    }
    
    // Fixed reference to WeatherType enum
    public static void TriggerWeatherChanged(WeatherType weather)
    {
        onWeatherChanged?.Invoke(weather);
    }
    
    public static void TriggerDayChanged(bool isDay)
    {
        onDayChanged?.Invoke(isDay);
    }
    
    public static void TriggerCustomerServed()
    {
        onCustomerServed?.Invoke();
    }
    
    public static void TriggerMoneyChanged(float newAmount)
    {
        onMoneyChanged?.Invoke(newAmount);
    }
}
