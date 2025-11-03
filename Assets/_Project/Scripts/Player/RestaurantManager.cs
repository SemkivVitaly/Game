using UnityEngine;
using Unity.Netcode;
using System;
using System.Collections.Generic;

// Уровень класса ресторана
public enum RestaurantClass
{
    Homeless,     // Бездомные
    Middle,       // Средний класс
    High,         // Высокий класс
    VIP           // VIP гости
}

// Тип декорации
public enum DecorationType
{
    Wall,
    Floor,
    Furniture,
    Lighting,
    Art
}

// Декорация для ресторана
[System.Serializable]
public struct Decoration : INetworkSerializable
{
    public int id;
    public string name;
    public DecorationType type;
    public ItemRarity rarity;
    public int ratingBonus;
    public int cost;
    public bool isBroken;
    
    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref id);
        serializer.SerializeValue(ref name);
        serializer.SerializeValue(ref type);
        serializer.SerializeValue(ref rarity);
        serializer.SerializeValue(ref ratingBonus);
        serializer.SerializeValue(ref cost);
        serializer.SerializeValue(ref isBroken);
    }
}

// Управляет системой ресторана
public class RestaurantManager : NetworkBehaviour
{
    [Header("Restaurant Stats")]
    [SerializeField] private NetworkVariable<int> rating = new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    [SerializeField] private NetworkVariable<int> popularity = new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    [SerializeField] private NetworkVariable<int> money = new(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    [SerializeField] private NetworkVariable<int> restaurantLevel = new(1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    
    [Header("Restaurant Properties")]
    [SerializeField] private NetworkVariable<RestaurantClass> currentClass = new(RestaurantClass.Homeless, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    [SerializeField] private NetworkVariable<int> tableCount = new(2, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    [SerializeField] private NetworkVariable<int> chairCount = new(4, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    
    [Header("References")]
    [SerializeField] private CharacterStats characterStats;
    [SerializeField] private InventoryManager inventoryManager;
    
    // База данных декораций
    private Dictionary<int, Decoration> decorationDatabase = new Dictionary<int, Decoration>();
    
    // Установленные декорации (только ID, чтобы избежать проблем с NetworkList)
    public NetworkList<int> installedDecorationIds;
    
    private void Awake()
    {
        installedDecorationIds = new NetworkList<int>();
        
        InitializeDecorationDatabase();
    }
    
    private void Start()
    {
        if (characterStats == null)
        {
            characterStats = GetComponent<CharacterStats>();
        }
        
        if (inventoryManager == null)
        {
            inventoryManager = GetComponent<InventoryManager>();
        }
    }
    
    private void InitializeDecorationDatabase()
    {
        // Пример декораций
        decorationDatabase.Add(1, new Decoration
        {
            id = 1,
            name = "Wooden Table",
            type = DecorationType.Furniture,
            rarity = ItemRarity.Common,
            ratingBonus = 5,
            cost = 50,
            isBroken = false
        });
        
        decorationDatabase.Add(2, new Decoration
        {
            id = 2,
            name = "Leather Chair",
            type = DecorationType.Furniture,
            rarity = ItemRarity.Rare,
            ratingBonus = 15,
            cost = 150,
            isBroken = false
        });
        
        decorationDatabase.Add(3, new Decoration
        {
            id = 3,
            name = "Crystal Chandelier",
            type = DecorationType.Lighting,
            rarity = ItemRarity.Legendary,
            ratingBonus = 30,
            cost = 500,
            isBroken = false
        });
    }
    
    void Update()
    {
        if (IsServer)
        {
            UpdateRestaurantClass();
            UpdatePopularity();
        }
    }
    
    private void UpdateRestaurantClass()
    {
        RestaurantClass newClass = RestaurantClass.Homeless;
        
        if (rating.Value >= 1000) newClass = RestaurantClass.VIP;
        else if (rating.Value >= 500) newClass = RestaurantClass.High;
        else if (rating.Value >= 100) newClass = RestaurantClass.Middle;
        
        if (currentClass.Value != newClass)
        {
            currentClass.Value = newClass;
            // Отправляем уведомление об изменении класса
            OnRestaurantClassChangedClientRpc(newClass.ToString());
        }
    }
    
    private void UpdatePopularity()
    {
        // Популярность зависит от рейтинга и декораций
        int basePopularity = rating.Value / 10;
        int decorationBonus = 0;
        
        foreach (var decorationId in installedDecorationIds)
        {
            if (decorationDatabase.ContainsKey(decorationId))
            {
                var decoration = decorationDatabase[decorationId];
                if (!decoration.isBroken)
                {
                    decorationBonus += decoration.ratingBonus / 2;
                }
            }
        }
        
        int newPopularity = basePopularity + decorationBonus;
        if (popularity.Value != newPopularity)
        {
            popularity.Value = newPopularity;
        }
    }
    
    [ServerRpc]
    public void AddRatingServerRpc(int amount)
    {
        rating.Value += amount;
    }
    
    [ServerRpc]
    public void RemoveRatingServerRpc(int amount)
    {
        rating.Value = Mathf.Max(0, rating.Value - amount);
    }
    
    [ServerRpc]
    public void AddMoneyServerRpc(int amount)
    {
        money.Value += amount;
    }
    
    [ServerRpc]
    public void RemoveMoneyServerRpc(int amount)
    {
        money.Value = Mathf.Max(0, money.Value - amount);
    }
    
    [ServerRpc]
    public void InstallDecorationServerRpc(int decorationId)
    {
        if (!decorationDatabase.ContainsKey(decorationId)) return;
        
        Decoration decoration = decorationDatabase[decorationId];
        
        // Проверяем, достаточно ли денег
        if (money.Value < decoration.cost) return;
        
        // Снимаем деньги
        RemoveMoneyServerRpc(decoration.cost);
        
        // Устанавливаем декорацию
        installedDecorationIds.Add(decorationId);
        
        // Увеличиваем рейтинг
        AddRatingServerRpc(decoration.ratingBonus);
    }
    
    [ServerRpc]
    public void RepairDecorationServerRpc(int decorationIndex)
    {
        if (decorationIndex < 0 || decorationIndex >= installedDecorationIds.Count) return;
        
        int decorationId = installedDecorationIds[decorationIndex];
        if (!decorationDatabase.ContainsKey(decorationId)) return;
        
        Decoration decoration = decorationDatabase[decorationId];
        if (!decoration.isBroken) return;
        
        // Стоимость ремонта зависит от редкости
        int repairCost = decoration.cost / 4;
        if (decoration.rarity == ItemRarity.Rare) repairCost *= 2;
        if (decoration.rarity == ItemRarity.Legendary) repairCost *= 3;
        
        // Проверяем, достаточно ли денег
        if (money.Value < repairCost) return;
        
        // Снимаем деньги
        RemoveMoneyServerRpc(repairCost);
        
        // Ремонтируем декорацию
        decoration.isBroken = false;
        decorationDatabase[decorationId] = decoration;
        
        // Восстанавливаем бонус к рейтингу
        AddRatingServerRpc(decoration.ratingBonus);
    }
    
    [ServerRpc]
    public void AddTableServerRpc()
    {
        // Стоимость добавления стола
        int cost = 100 * (tableCount.Value + 1);
        
        // Проверяем, достаточно ли денег
        if (money.Value < cost) return;
        
        // Снимаем деньги
        RemoveMoneyServerRpc(cost);
        
        // Добавляем стол
        tableCount.Value++;
    }
    
    [ServerRpc]
    public void AddChairServerRpc()
    {
        // Стоимость добавления стула
        int cost = 50 * (chairCount.Value + 1);
        
        // Проверяем, достаточно ли денег
        if (money.Value < cost) return;
        
        // Снимаем деньги
        RemoveMoneyServerRpc(cost);
        
        // Добавляем стул
        chairCount.Value++;
    }
    
    // Получить бонус к рейтингу от всех декораций
    public int GetDecorationRatingBonus()
    {
        int bonus = 0;
        foreach (var decorationId in installedDecorationIds)
        {
            if (decorationDatabase.ContainsKey(decorationId))
            {
                var decoration = decorationDatabase[decorationId];
                if (!decoration.isBroken)
                {
                    bonus += decoration.ratingBonus;
                }
            }
        }
        return bonus;
    }
    
    // Получить все доступные декорации для покупки
    public List<Decoration> GetAvailableDecorations()
    {
        List<Decoration> available = new List<Decoration>();
        
        foreach (var decoration in decorationDatabase.Values)
        {
            // В реальной реализации здесь будет проверка уровня ресторана
            // и разблокированных декораций
            available.Add(decoration);
        }
        
        return available;
    }
    
    // Получить установленные декорации
    public List<Decoration> GetInstalledDecorations()
    {
        List<Decoration> installed = new List<Decoration>();
        
        foreach (var decorationId in installedDecorationIds)
        {
            if (decorationDatabase.ContainsKey(decorationId))
            {
                installed.Add(decorationDatabase[decorationId]);
            }
        }
        
        return installed;
    }
    
    // Проверить, может ли игрок позволить себе декорацию
    public bool CanAffordDecoration(int decorationId)
    {
        if (!decorationDatabase.ContainsKey(decorationId)) return false;
        
        Decoration decoration = decorationDatabase[decorationId];
        return money.Value >= decoration.cost;
    }
    
    // Получить данные о ресторане
    public int GetRating() => rating.Value;
    public int GetPopularity() => popularity.Value;
    public int GetMoney() => money.Value;
    public RestaurantClass GetRestaurantClass() => currentClass.Value;
    public int GetTableCount() => tableCount.Value;
    public int GetChairCount() => chairCount.Value;
    public int GetRestaurantLevel() => restaurantLevel.Value;
    
    [ClientRpc]
    private void OnRestaurantClassChangedClientRpc(string newClass)
    {
        // Уведомляем клиентов об изменении класса ресторана
        Debug.Log($"Restaurant class changed to: {newClass}");
    }

    // Регистрация поданного блюда: влияет на рейтинг и деньги
    [ServerRpc]
    public void RegisterServedDishServerRpc(ItemRarity dishRarity, Freshness freshness, int basePrice)
    {
        // База рейтинга от редкости блюда
        int baseRatingGain = dishRarity switch
        {
            ItemRarity.Common => 5,
            ItemRarity.Rare => 12,
            ItemRarity.Legendary => 25,
            _ => 5
        };

        // Модификатор от свежести
        float freshnessMultiplier = freshness switch
        {
            Freshness.Fresh => 1.0f,      // максимальный рейтинг
            Freshness.Aged => 0.5f,       // половина
            Freshness.Spoiled => 0.2f,    // минимальный рейтинг
            _ => 1.0f
        };

        int ratingDelta = Mathf.RoundToInt(baseRatingGain * freshnessMultiplier);
        if (freshness == Freshness.Spoiled)
        {
            // Доп. штраф к репутации
            ratingDelta = Mathf.Max(0, ratingDelta - 5);
            RemoveRatingServerRpc(5);
        }
        else
        {
            AddRatingServerRpc(ratingDelta);
        }

        // Денежная награда от редкости и свежести
        float rarityMultiplier = dishRarity switch
        {
            ItemRarity.Common => 1.0f,
            ItemRarity.Rare => 1.8f,
            ItemRarity.Legendary => 3.0f,
            _ => 1.0f
        };
        float price = basePrice * rarityMultiplier * freshnessMultiplier;
        AddMoneyServerRpc(Mathf.RoundToInt(price));
    }
}