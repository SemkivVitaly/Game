using UnityEngine;
using System.Security.Cryptography;
using System.Text;
using BumStorane.Player;
using BumStorane.Items;

public class AntiCheatManager : MonoBehaviour
{
    private static AntiCheatManager _instance;
    
    public static AntiCheatManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<AntiCheatManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("AntiCheatManager");
                    _instance = go.AddComponent<AntiCheatManager>();
                }
            }
            return _instance;
        }
    }
    
    [Header("Anti-Cheat Settings")]
    public bool enableAntiCheat = true;
    public float validationInterval = 5f;
    public string integrityHash = "";
    
    private float validationTimer = 0f;
    
    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAntiCheat();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void InitializeAntiCheat()
    {
        // Generate a simple hash for integrity checking
        integrityHash = GenerateHash(Application.productName + Application.version + "AntiCheatSalt");
        
        Debug.Log("Anti-Cheat system initialized");
    }
    
    private void Update()
    {
        if (!enableAntiCheat) return;
        
        validationTimer += Time.deltaTime;
        if (validationTimer >= validationInterval)
        {
            PerformPeriodicValidation();
            validationTimer = 0f;
        }
    }
    
    private void PerformPeriodicValidation()
    {
        // This would typically validate all connected players
        // For single player, we'll just validate local player data
        ValidateLocalPlayer();
    }
    
    private void ValidateLocalPlayer()
    {
        // Get player components
        CharacterStats playerStats = FindObjectOfType<CharacterStats>();
        PlayerInventory playerInventory = FindObjectOfType<PlayerInventory>();
        // Removed PlayerMovement since it doesn't exist
        
        if (playerStats != null)
        {
            ValidatePlayerStats(playerStats);
        }
        
        if (playerInventory != null)
        {
            ValidatePlayerInventory(playerInventory);
        }
        
        // Removed PlayerMovement validation since it doesn't exist
    }
    
    private void ValidatePlayerStats(CharacterStats stats)
    {
        // Simple validation - check if stats are within reasonable bounds
        if (stats.Health.Value < 0 || stats.Health.Value > 100)
        {
            ReportCheat("Invalid health value: " + stats.Health.Value);
        }
        
        if (stats.Hunger.Value < 0 || stats.Hunger.Value > 100)
        {
            ReportCheat("Invalid hunger value: " + stats.Hunger.Value);
        }
        
        if (stats.Thirst.Value < 0 || stats.Thirst.Value > 100)
        {
            ReportCheat("Invalid thirst value: " + stats.Thirst.Value);
        }
        
        if (stats.Energy.Value < 0 || stats.Energy.Value > 100)
        {
            ReportCheat("Invalid energy value: " + stats.Energy.Value);
        }
        
        if (stats.Hygiene.Value < 0 || stats.Hygiene.Value > 100)
        {
            ReportCheat("Invalid hygiene value: " + stats.Hygiene.Value);
        }
        
        if (stats.BladderNeed.Value < 0 || stats.BladderNeed.Value > 100)
        {
            ReportCheat("Invalid bladder value: " + stats.BladderNeed.Value);
        }
        
        if (stats.BowelsNeed.Value < 0 || stats.BowelsNeed.Value > 100)
        {
            ReportCheat("Invalid bowel value: " + stats.BowelsNeed.Value);
        }
    }
    
    private void ValidatePlayerInventory(PlayerInventory inventory)
    {
        var items = inventory.GetItems();
        // Simple validation - check if inventory has reasonable number of items
        if (items.Count > 100) // Assuming 100 is a reasonable max
        {
            ReportCheat("Too many items in inventory: " + items.Count);
        }
        
        // Check for invalid item states
        foreach (var item in items)
        {
            if (item.ItemID < -1) // -1 is valid for empty slots
            {
                ReportCheat("Invalid item ID: " + item.ItemID);
            }
            
            if (item.StackSize < 0)
            {
                ReportCheat("Invalid stack size: " + item.StackSize);
            }
        }
    }
    
    // Removed ValidatePlayerMovement since PlayerMovement doesn't exist
    
    private void ReportCheat(string reason)
    {
        Debug.LogWarning("Cheat detected: " + reason);
        // In a real implementation, you might:
        // - Send a report to a server
        // - Punish the player
        // - Close the game
        // - etc.
    }
    
    public string GenerateHash(string input)
    {
        using (SHA256 sha256Hash = SHA256.Create())
        {
            // ComputeHash - returns byte array
            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
            
            // Convert byte array to string
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("x2"));
            }
            return builder.ToString();
        }
    }
    
    // Public methods for other systems to report suspicious activity
    public void ReportSuspiciousActivity(string activity)
    {
        if (!enableAntiCheat) return;
        
        Debug.LogWarning("Suspicious activity reported: " + activity);
    }
}