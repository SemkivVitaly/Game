using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;

// Тип NPC
public enum NPCType
{
    Homeless,
    MiddleClass,
    HighClass,
    VIP,
    Shopkeeper,
    Technician
}

// Статус NPC
public enum NPCStatus
{
    Idle,
    Walking,
    Eating,
    Working,
    Sleeping
}

// Управляет NPC в мире
public class NPCManager : NetworkBehaviour
{
    [Header("NPC Settings")]
    [SerializeField] private List<Transform> npcSpawnPoints = new List<Transform>();
    [SerializeField] private GameObject npcPrefab;
    [SerializeField] private int maxNPCs = 50;
    
    [Header("NPC Behavior")]
    [SerializeField] private float spawnInterval = 10f;
    [SerializeField] private float movementSpeed = 2f;
    [SerializeField] private float idleTime = 5f;
    
    private List<NPC> activeNPCs = new List<NPC>();
    private float spawnTimer = 0f;
    
    private void Update()
    {
        if (!IsServer) return;
        
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval && activeNPCs.Count < maxNPCs)
        {
            SpawnNPC();
            spawnTimer = 0f;
        }
        
        // Обновляем поведение NPC
        foreach (var npc in activeNPCs)
        {
            if (npc != null)
            {
                npc.UpdateBehavior();
            }
        }
    }
    
    private void SpawnNPC()
    {
        if (npcPrefab == null || npcSpawnPoints.Count == 0) return;
        
        // Выбираем случайную точку спавна
        int spawnIndex = Random.Range(0, npcSpawnPoints.Count);
        Transform spawnPoint = npcSpawnPoints[spawnIndex];
        
        // Создаем NPC
        GameObject npcObject = Instantiate(npcPrefab, spawnPoint.position, spawnPoint.rotation);
        NPC npc = npcObject.GetComponent<NPC>();
        
        if (npc != null)
        {
            // Инициализируем NPC
            npc.Initialize(GetRandomNPCType());
            activeNPCs.Add(npc);
            
            // Spawn на сервере
            var netObj = npcObject.GetComponent<NetworkObject>();
            if (netObj != null && NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer)
            {
                netObj.Spawn();
            }
        }
    }
    
    private NPCType GetRandomNPCType()
    {
        // Вероятности появления разных типов NPC зависят от времени и других факторов
        int rand = Random.Range(0, 100);
        
        if (rand < 50) return NPCType.Homeless;
        if (rand < 80) return NPCType.MiddleClass;
        if (rand < 95) return NPCType.HighClass;
        return NPCType.VIP;
    }
    
    // Регистрируем NPC для отслеживания на карте
    public void RegisterNPC(NPC npc)
    {
        if (!activeNPCs.Contains(npc))
        {
            activeNPCs.Add(npc);
            
            // Регистрируем NPC в мини-карте
            if (GameUIManager.Instance != null)
            {
                // GameUIManager.Instance.RegisterNPC(npc.transform);
            }
        }
    }
    
    // Удаляем NPC из отслеживания
    public void UnregisterNPC(NPC npc)
    {
        activeNPCs.Remove(npc);
        
        // Удаляем NPC из мини-карты
        if (GameUIManager.Instance != null)
        {
            // GameUIManager.Instance.UnregisterNPC(npc.transform);
        }
    }
    
    // Получить всех активных NPC
    public List<NPC> GetActiveNPCs()
    {
        return new List<NPC>(activeNPCs);
    }
    
    // Получить NPC определенного типа
    public List<NPC> GetNPCsByType(NPCType type)
    {
        List<NPC> result = new List<NPC>();
        foreach (var npc in activeNPCs)
        {
            if (npc != null && npc.GetNPCType() == type)
            {
                result.Add(npc);
            }
        }
        return result;
    }
}

// Класс NPC
public class NPC : NetworkBehaviour
{
    [SerializeField] private NPCType npcType;
    [SerializeField] private NPCStatus currentStatus = NPCStatus.Idle;
    
    [Header("Stats")]
    [SerializeField] private int money = 100;
    [SerializeField] private int hunger = 100;
    [SerializeField] private int happiness = 50;
    
    private Vector3 targetPosition;
    private float idleTimer = 0f;
    private NPCManager npcManager;
    
    public void Initialize(NPCType type)
    {
        npcType = type;
        SetInitialStats();
        ChooseNewTarget();
    }
    
    private void SetInitialStats()
    {
        switch (npcType)
        {
            case NPCType.Homeless:
                money = Random.Range(0, 20);
                happiness = Random.Range(20, 50);
                break;
            case NPCType.MiddleClass:
                money = Random.Range(100, 500);
                happiness = Random.Range(50, 80);
                break;
            case NPCType.HighClass:
                money = Random.Range(500, 2000);
                happiness = Random.Range(70, 90);
                break;
            case NPCType.VIP:
                money = Random.Range(2000, 10000);
                happiness = Random.Range(80, 100);
                break;
        }
    }
    
    public void UpdateBehavior()
    {
        switch (currentStatus)
        {
            case NPCStatus.Idle:
                UpdateIdle();
                break;
            case NPCStatus.Walking:
                UpdateWalking();
                break;
            case NPCStatus.Eating:
                UpdateEating();
                break;
        }
    }
    
    private void UpdateIdle()
    {
        idleTimer += Time.deltaTime;
        if (idleTimer >= 5f) // Время простоя
        {
            ChooseNewActivity();
            idleTimer = 0f;
        }
    }
    
    private void UpdateWalking()
    {
        // Двигаемся к цели
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, 2f * Time.deltaTime);
        
        // Проверяем, достигли ли цели
        if (Vector3.Distance(transform.position, targetPosition) < 0.5f)
        {
            currentStatus = NPCStatus.Idle;
            ChooseNewTarget();
        }
    }
    
    private void UpdateEating()
    {
        // Логика поедания еды
        hunger = Mathf.Min(100, hunger + 10);
        if (hunger >= 100)
        {
            currentStatus = NPCStatus.Idle;
        }
    }
    
    private void ChooseNewActivity()
    {
        int rand = Random.Range(0, 100);
        
        if (rand < 60) // 60% шанс продолжить идти
        {
            currentStatus = NPCStatus.Walking;
        }
        else if (rand < 80) // 20% шанс поесть
        {
            currentStatus = NPCStatus.Eating;
        }
        else // 20% шанс остаться на месте
        {
            currentStatus = NPCStatus.Idle;
        }
    }
    
    private void ChooseNewTarget()
    {
        // Выбираем новую цель для движения
        targetPosition = transform.position + new Vector3(Random.Range(-10f, 10f), 0, Random.Range(-10f, 10f));
    }
    
    // Взаимодействие с игроком
    public void InteractWithPlayer(Player player)
    {
        // Логика взаимодействия зависит от типа NPC
        switch (npcType)
        {
            case NPCType.Shopkeeper:
                // Открыть магазин
                OpenShop(player);
                break;
            case NPCType.Technician:
                // Починить предметы
                RepairItems(player);
                break;
            default:
                // Обычный диалог
                StartConversation(player);
                break;
        }
    }
    
    private void OpenShop(Player player)
    {
        // Логика открытия магазина
        Debug.Log("Opening shop with NPC");
    }
    
    private void RepairItems(Player player)
    {
        // Логика ремонта предметов
        Debug.Log("Repairing items with technician NPC");
    }
    
    private void StartConversation(Player player)
    {
        // Логика диалога
        Debug.Log($"Starting conversation with {npcType} NPC");
        
        // Влияние настроения NPC на диалог
        if (happiness < 30)
        {
            // NPC злой или грустный
            Debug.Log("NPC is in a bad mood");
        }
        else if (happiness > 70)
        {
            // NPC счастлив
            Debug.Log("NPC is in a good mood");
        }
    }
    
    // Получить тип NPC
    public NPCType GetNPCType()
    {
        return npcType;
    }
    
    // Получить уровень богатства NPC
    public int GetMoney()
    {
        return money;
    }
    
    // Проверить, может ли NPC позволить себе товар
    public bool CanAfford(int cost)
    {
        return money >= cost;
    }
    
    // Потратить деньги
    public void SpendMoney(int amount)
    {
        money = Mathf.Max(0, money - amount);
    }
    
    // Получить деньги
    public void ReceiveMoney(int amount)
    {
        money += amount;
    }
}