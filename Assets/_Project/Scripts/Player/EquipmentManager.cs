using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;

// Состояние одежды
public enum ClothingCondition
{
    New,          // 100-80% прочности
    Worn,         // 80-40% прочности
    Torn,         // меньше 40% прочности
    Clean,        // 100-70% чистоты
    SlightlyDirty,// 70-40% чистоты
    Dirty         // меньше 40% чистоты
}

// Редкость одежды
public enum ClothingRarity
{
    Common,       // Обычная
    Rare,         // Редкая
    Legendary     // Легендарная
}

// Данные об одежде
[System.Serializable]
public struct ClothingData
{
    public int id;
    public string name;
    public ClothingRarity rarity;
    public int maxDurability;
    public int currentDurability;
    public int maxCleanliness;
    public int currentCleanliness;
    public int healthBonus;
    public int coldProtectionBonus;
    public int heatProtectionBonus;
    public int damageBonus;
    public int agilityPenalty;
    
    public ClothingCondition GetDurabilityCondition()
    {
        float percentage = (float)currentDurability / maxDurability;
        if (percentage >= 0.8f) return ClothingCondition.New;
        if (percentage >= 0.4f) return ClothingCondition.Worn;
        return ClothingCondition.Torn;
    }
    
    public ClothingCondition GetCleanlinessCondition()
    {
        float percentage = (float)currentCleanliness / maxCleanliness;
        if (percentage >= 0.7f) return ClothingCondition.Clean;
        if (percentage >= 0.4f) return ClothingCondition.SlightlyDirty;
        return ClothingCondition.Dirty;
    }
}

// Управляет экипировкой персонажа.
public class EquipmentManager : NetworkBehaviour
{
    [SerializeField] private CharacterStats stats;
    [SerializeField] private SkillManager skillManager;
    [SerializeField] private List<ClothingItemData> clothingItems = new List<ClothingItemData>();
    [SerializeField] private List<GameObject> clothingItemPrefabs = new List<GameObject>();
    [SerializeField] private Transform[] slotAttachPoints = new Transform[8];

    // Слоты под одежду
    public NetworkVariable<int> headSlot = new(-1);           // Слот под головной убор
    public NetworkVariable<int> rightHandSlot = new(-1);      // Слот на правую руку
    public NetworkVariable<int> leftHandSlot = new(-1);       // Слот на левую руку
    public NetworkVariable<int> bodySlot = new(-1);           // Слот под куртку и футболку
    public NetworkVariable<int> legsSlot = new(-1);           // Слот под штаны
    public NetworkVariable<int> leftFootSlot = new(-1);       // Слот на левую ногу
    public NetworkVariable<int> rightFootSlot = new(-1);      // Слот на правую ногу
    public NetworkVariable<int> backpackSlot = new(-1);       // Слот под рюкзак
    
    // Данные об одежде (в реальной реализации это будет храниться в ScriptableObject или базе данных)
    private Dictionary<int, ClothingItemData> clothingDatabase = new Dictionary<int, ClothingItemData>();
    private Dictionary<int, GameObject> clothingPrefabDatabase = new Dictionary<int, GameObject>();
    // Текущее состояние одежды (прочность и чистота)
    private Dictionary<int, int> clothingDurability = new Dictionary<int, int>();
    private Dictionary<int, int> clothingCleanliness = new Dictionary<int, int>();
    // Отрисованные визуалы по слотам
    private Dictionary<int, GameObject> spawnedVisualsBySlot = new Dictionary<int, GameObject>();
    
    // Экипированная одежда
    public NetworkList<int> equippedClothing;

    private void Awake()
    {
        equippedClothing = new NetworkList<int>();
        
        // Initialize clothing database with sample items
        InitializeClothingDatabase();
    }

    private void Start()
    {
        if (stats == null)
        {
            stats = GetComponent<CharacterStats>();
        }
        
        if (skillManager == null)
        {
            skillManager = GetComponent<SkillManager>();
        }
    }
    
    private void InitializeClothingDatabase()
    {
        // Build lookup from serialized list
        clothingDatabase.Clear();
        clothingPrefabDatabase.Clear();
        for (int i = 0; i < clothingItems.Count; i++)
        {
            var data = clothingItems[i];
            if (data != null)
            {
                clothingDatabase[data.id] = data;
                if (i < clothingItemPrefabs.Count && clothingItemPrefabs[i] != null)
                {
                    clothingPrefabDatabase[data.id] = clothingItemPrefabs[i];
                }
            }
        }
    }

    [ServerRpc]
    public void EquipItemServerRpc(int slotIndex, int clothingId)
    {
        // Проверить, что предмет можно экипировать в этот слот
        // В реальной реализации здесь будет проверка через ScriptableObject
        
        // Сохранить старую одежду, если она была
        int oldClothingId = GetClothingIdInSlot(slotIndex);
        
        // Обновить NetworkVariable соответствующего слота
        switch (slotIndex)
        {
            case 0: headSlot.Value = clothingId; break;
            case 1: rightHandSlot.Value = clothingId; break;
            case 2: leftHandSlot.Value = clothingId; break;
            case 3: bodySlot.Value = clothingId; break;
            case 4: legsSlot.Value = clothingId; break;
            case 5: leftFootSlot.Value = clothingId; break;
            case 6: rightFootSlot.Value = clothingId; break;
            case 7: backpackSlot.Value = clothingId; break;
        }
        
        // Обновить бонусы к CharacterStats
        ApplyClothingBonuses(clothingId, true);

        // Инициализировать состояние экипированной одежды, если его нет
        if (clothingId != -1)
        {
            if (!clothingDurability.ContainsKey(clothingId)) clothingDurability[clothingId] = 100;
            if (!clothingCleanliness.ContainsKey(clothingId)) clothingCleanliness[clothingId] = 100;
        }
        
        // Рассылаем всем клиентам информацию о смене визуала
        UpdateVisualsClientRpc(slotIndex, clothingId);
    }
    
    [ServerRpc]
    public void UnequipItemServerRpc(int slotIndex)
    {
        // Получить ID одежды в слоте
        int clothingId = GetClothingIdInSlot(slotIndex);
        if (clothingId == -1) return;
        
        // Удалить одежду из слота
        switch (slotIndex)
        {
            case 0: headSlot.Value = -1; break;
            case 1: rightHandSlot.Value = -1; break;
            case 2: leftHandSlot.Value = -1; break;
            case 3: bodySlot.Value = -1; break;
            case 4: legsSlot.Value = -1; break;
            case 5: leftFootSlot.Value = -1; break;
            case 6: rightFootSlot.Value = -1; break;
            case 7: backpackSlot.Value = -1; break;
        }
        
        // Удалить бонусы
        ApplyClothingBonuses(clothingId, false);
        
        // Рассылаем всем клиентам информацию о смене визуала
        UpdateVisualsClientRpc(slotIndex, -1);
    }

    [ClientRpc]
    private void UpdateVisualsClientRpc(int slotIndex, int clothingId)
    {
        // Отображение/скрытие 3D моделей одежды по слотам
        if (slotIndex < 0 || slotIndex >= slotAttachPoints.Length) return;
        var attach = slotAttachPoints[slotIndex];
        if (attach == null) return;

        // Удаляем старый визуал
        if (spawnedVisualsBySlot.TryGetValue(slotIndex, out var existing) && existing != null)
        {
            Destroy(existing);
            spawnedVisualsBySlot.Remove(slotIndex);
        }

        // Если есть одежда и для нее есть префаб — создаем визуал
        if (clothingId != -1 && clothingPrefabDatabase.TryGetValue(clothingId, out var prefab) && prefab != null)
        {
            var go = Instantiate(prefab, attach);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            spawnedVisualsBySlot[slotIndex] = go;
        }
    }
    
    private int GetClothingIdInSlot(int slotIndex)
    {
        switch (slotIndex)
        {
            case 0: return headSlot.Value;
            case 1: return rightHandSlot.Value;
            case 2: return leftHandSlot.Value;
            case 3: return bodySlot.Value;
            case 4: return legsSlot.Value;
            case 5: return leftFootSlot.Value;
            case 6: return rightFootSlot.Value;
            case 7: return backpackSlot.Value;
            default: return -1;
        }
    }
    
    private void ApplyClothingBonuses(int clothingId, bool isEquipping)
    {
        if (stats == null) return;
        
        if (!clothingDatabase.TryGetValue(clothingId, out var clothing))
        {
            return;
        }

        int sign = isEquipping ? 1 : -1;

        // Apply primary stat modifiers
        stats.MaxHealth.Value = Mathf.Max(1, stats.MaxHealth.Value + sign * clothing.healthBonus);
        stats.ColdProtection.Value += sign * clothing.coldResistance;

        // Example: gloves like oven mitt in right hand reduce cutting efficiency
        // We model this as an agility penalty affecting Damage/Agility slightly
        if (skillManager != null && clothing.slot == ClothingSlot.RightHand)
        {
            // Apply a small penalty to Agility when equipping certain right-hand items
            // Use item rarity as a proxy for balance (common gloves penalize more)
            int agilityDelta = clothing.rarity == ItemRarity.Common ? -2 : clothing.rarity == ItemRarity.Rare ? -1 : 0;
            stats.Agility.Value = Mathf.Max(0, stats.Agility.Value + sign * agilityDelta);
        }
    }

    // Получить проценты чистоты и прочности одежды по ID
    public int GetClothingCleanlinessPercent(int clothingId)
    {
        if (clothingCleanliness.TryGetValue(clothingId, out var value)) return value;
        return 100;
    }

    public int GetClothingDurabilityPercent(int clothingId)
    {
        if (clothingDurability.TryGetValue(clothingId, out var value)) return value;
        return 100;
    }

    // Удобные помощники для статусов по требованиям ТЗ
    public bool IsClothingDirty(int clothingId)
    {
        int c = GetClothingCleanlinessPercent(clothingId);
        return c < 40; // <40% -> "Грязная"
    }

    public bool IsClothingTorn(int clothingId)
    {
        int d = GetClothingDurabilityPercent(clothingId);
        return d < 40; // <40% -> "Рваная"
    }
    
    // Методы для взаимодействия с одеждой
    [ServerRpc]
    public void CleanClothingServerRpc(int clothingId)
    {
        // В реальной реализации здесь будет логика очистки одежды
    }
    
    [ServerRpc]
    public void RepairClothingServerRpc(int clothingId)
    {
        // В реальной реализации здесь будет логика ремонта одежды
    }
    
    private bool IsClothingEquipped(int clothingId)
    {
        return headSlot.Value == clothingId ||
               rightHandSlot.Value == clothingId ||
               leftHandSlot.Value == clothingId ||
               bodySlot.Value == clothingId ||
               legsSlot.Value == clothingId ||
               leftFootSlot.Value == clothingId ||
               rightFootSlot.Value == clothingId ||
               backpackSlot.Value == clothingId;
    }
    
    // Получить данные об одежде по ID
    public ClothingItemData GetClothingData(int clothingId)
    {
        clothingDatabase.TryGetValue(clothingId, out var data);
        return data;
    }
    
    // Получить все экипированные предметы одежды
    public List<int> GetEquippedClothing()
    {
        List<int> equipped = new List<int>();
        
        int[] slotValues = {
            headSlot.Value, rightHandSlot.Value, leftHandSlot.Value,
            bodySlot.Value, legsSlot.Value, leftFootSlot.Value,
            rightFootSlot.Value, backpackSlot.Value
        };
        
        foreach (int clothingId in slotValues)
        {
            if (clothingId != -1)
            {
                equipped.Add(clothingId);
            }
        }
        
        return equipped;
    }
}