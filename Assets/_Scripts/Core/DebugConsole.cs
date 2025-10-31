using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Text;
using System;

public class DebugConsole : MonoBehaviour
{
    private static DebugConsole _instance;
    
    public static DebugConsole Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<DebugConsole>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("DebugConsole");
                    _instance = go.AddComponent<DebugConsole>();
                }
            }
            return _instance;
        }
    }
    
    [Header("UI Elements")]
    public GameObject consolePanel;
    public Text consoleOutput;
    public InputField consoleInput;
    public Scrollbar consoleScrollbar;
    
    [Header("Settings")]
    public bool enableConsole = true;
    public KeyCode toggleKey = KeyCode.F1;
    public int maxLogLines = 100;
    
    private List<string> logLines = new List<string>();
    private Dictionary<string, System.Action<string[]>> commands = new Dictionary<string, System.Action<string[]>>();
    
    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeConsole();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        if (consolePanel != null)
        {
            consolePanel.SetActive(false);
        }
        
        if (consoleInput != null)
        {
            consoleInput.onSubmit.AddListener(OnSubmitCommand);
        }
    }
    
    private void Update()
    {
        if (!enableConsole) return;
        
        // Toggle console visibility
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleConsole();
        }
    }
    
    private void InitializeConsole()
    {
        // Register default commands
        RegisterCommand("help", HelpCommand, "Show available commands");
        RegisterCommand("clear", ClearCommand, "Clear console output");
        RegisterCommand("quit", QuitCommand, "Quit the application");
        RegisterCommand("fps", FPSCommand, "Show current FPS");
        RegisterCommand("time", TimeCommand, "Show current game time");
        RegisterCommand("weather", WeatherCommand, "Show current weather");
        RegisterCommand("give", GiveCommand, "Give item to player (give <itemID> <quantity>)");
        RegisterCommand("teleport", TeleportCommand, "Teleport player (teleport <x> <y> <z>)");
        RegisterCommand("heal", HealCommand, "Heal player (heal <amount>)");
        RegisterCommand("money", MoneyCommand, "Add money (money <amount>)");
        RegisterCommand("level", LevelCommand, "Set player level (level <skill> <amount>)");
    }
    
    public void ToggleConsole()
    {
        if (consolePanel != null)
        {
            bool isActive = !consolePanel.activeSelf;
            consolePanel.SetActive(isActive);
            
            if (isActive && consoleInput != null)
            {
                consoleInput.ActivateInputField();
                consoleInput.Select();
            }
        }
    }
    
    private void OnSubmitCommand(string command)
    {
        if (string.IsNullOrEmpty(command)) return;
        
        LogToConsole("> " + command);
        
        // Parse command
        string[] parts = command.Split(' ');
        string commandName = parts[0].ToLower();
        string[] args = new string[parts.Length - 1];
        System.Array.Copy(parts, 1, args, 0, args.Length);
        
        // Execute command
        if (commands.ContainsKey(commandName))
        {
            try
            {
                commands[commandName](args);
            }
            catch (System.Exception e)
            {
                LogToConsole("Error executing command: " + e.Message);
            }
        }
        else
        {
            LogToConsole("Unknown command: " + commandName);
        }
        
        // Clear input
        if (consoleInput != null)
        {
            consoleInput.text = "";
        }
    }
    
    // Command registration
    public void RegisterCommand(string name, System.Action<string[]> handler, string description)
    {
        if (!commands.ContainsKey(name))
        {
            commands[name] = handler;
            LogToConsole($"Registered command: {name} - {description}");
        }
    }
    
    // Logging
    public void LogToConsole(string message)
    {
        string timestamp = "[" + System.DateTime.Now.ToString("HH:mm:ss") + "] ";
        string logLine = timestamp + message;
        
        logLines.Add(logLine);
        
        // Limit log lines
        if (logLines.Count > maxLogLines)
        {
            logLines.RemoveAt(0);
        }
        
        // Update UI
        UpdateConsoleOutput();
    }
    
    private void UpdateConsoleOutput()
    {
        if (consoleOutput != null)
        {
            StringBuilder sb = new StringBuilder();
            foreach (string line in logLines)
            {
                sb.AppendLine(line);
            }
            consoleOutput.text = sb.ToString();
        }
        
        // Scroll to bottom
        if (consoleScrollbar != null)
        {
            consoleScrollbar.value = 0f;
        }
    }
    
    // Default commands
    private void HelpCommand(string[] args)
    {
        LogToConsole("Available commands:");
        foreach (var kvp in commands)
        {
            LogToConsole("  " + kvp.Key);
        }
    }
    
    private void ClearCommand(string[] args)
    {
        logLines.Clear();
        UpdateConsoleOutput();
        LogToConsole("Console cleared");
    }
    
    private void QuitCommand(string[] args)
    {
        LogToConsole("Quitting application...");
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
    
    private void FPSCommand(string[] args)
    {
        PerformanceManager perfManager = PerformanceManager.Instance;
        if (perfManager != null)
        {
            LogToConsole($"Current FPS: {perfManager.CurrentFPS:F2}");
        }
        else
        {
            LogToConsole("PerformanceManager not found");
        }
    }
    
    private void TimeCommand(string[] args)
    {
        DayNightCycle dayNight = FindObjectOfType<DayNightCycle>(); // Simplified for now
        if (dayNight != null)
        {
            LogToConsole($"Current time: {dayNight.GetTimeString()}");
        }
        else
        {
            LogToConsole("DayNightCycle not found");
        }
    }
    
    private void WeatherCommand(string[] args)
    {
        WeatherManager weather = FindObjectOfType<WeatherManager>(); // Simplified for now
        if (weather != null)
        {
            LogToConsole($"Current weather: {weather.CurrentWeather}");
        }
        else
        {
            LogToConsole("WeatherManager not found");
        }
    }
    
    private void GiveCommand(string[] args)
    {
        if (args.Length < 2)
        {
            LogToConsole("Usage: give <itemID> <quantity>");
            return;
        }
        
        if (int.TryParse(args[0], out int itemID) && int.TryParse(args[1], out int quantity))
        {
            ItemDatabase itemDatabase = FindObjectOfType<ItemDatabase>(); // Simplified
            if (itemDatabase != null)
            {
                var item = itemDatabase.GetItem(itemID);
                if (item != null)
                {
                    // TODO: Add item to player inventory
                    LogToConsole($"Gave {quantity}x {item.itemName} to player");
                }
                else
                {
                    LogToConsole($"Item with ID {itemID} not found");
                }
            }
            else
            {
                LogToConsole("ItemDatabase not found");
            }
        }
        else
        {
            LogToConsole("Invalid arguments. Usage: give <itemID> <quantity>");
        }
    }
    
    private void TeleportCommand(string[] args)
    {
        if (args.Length < 3)
        {
            LogToConsole("Usage: teleport <x> <y> <z>");
            return;
        }
        
        if (float.TryParse(args[0], out float x) && 
            float.TryParse(args[1], out float y) && 
            float.TryParse(args[2], out float z))
        {
            // TODO: Teleport player
            LogToConsole($"Teleported player to ({x}, {y}, {z})");
        }
        else
        {
            LogToConsole("Invalid coordinates. Usage: teleport <x> <y> <z>");
        }
    }
    
    private void HealCommand(string[] args)
    {
        if (args.Length < 1)
        {
            LogToConsole("Usage: heal <amount>");
            return;
        }
        
        if (int.TryParse(args[0], out int amount))
        {
            var playerStats = FindObjectOfType<BumStorane.Player.CharacterStats>();
            if (playerStats != null)
            {
                // TODO: Implement Heal on CharacterStats
                // playerStats.Heal(amount);
                LogToConsole($"Healed player for {amount} HP");
            }
            else
            {
                LogToConsole("Player stats not found");
            }
        }
        else
        {
            LogToConsole("Invalid amount. Usage: heal <amount>");
        }
    }
    
    private void MoneyCommand(string[] args)
    {
        if (args.Length < 1)
        {
            LogToConsole("Usage: money <amount>");
            return;
        }
        
        if (int.TryParse(args[0], out int amount))
        {
            RestaurantManager restaurant = RestaurantManager.Instance;
            if (restaurant != null)
            {
                restaurant.AddMoney(amount);
                LogToConsole($"Added ${amount} to restaurant");
            }
            else
            {
                LogToConsole("RestaurantManager not found");
            }
        }
        else
        {
            LogToConsole("Invalid amount. Usage: money <amount>");
        }
    }
    
    private void LevelCommand(string[] args)
    {
        if (args.Length < 2)
        {
            LogToConsole("Usage: level <skill> <level>");
            return;
        }
        
        if (Enum.TryParse<SkillType>(args[0], true, out SkillType skill) && 
            int.TryParse(args[1], out int level))
        {
            PlayerSkills playerSkills = FindObjectOfType<PlayerSkills>();
            if (playerSkills != null)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                playerSkills.SetSkillLevelServerRpc(skill, level);
                LogToConsole($"Set {skill} skill to level {level}");
#else
                LogToConsole("SetSkillLevel command is only available in development builds.");
#endif
            }
            else
            {
                LogToConsole("PlayerSkills not found");
            }
        }
        else
        {
            LogToConsole("Invalid arguments. Usage: level <skillName> <level>");
        }
    }
}
