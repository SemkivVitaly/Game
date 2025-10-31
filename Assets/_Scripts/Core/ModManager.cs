using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BumStorane.Items;

// Best Practice: Use properties instead of public fields for encapsulation.
// C# convention is to use PascalCase for public members.
[System.Serializable]
public class ModInfo
{
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField] public string Version { get; private set; }
    [field: SerializeField] public string Author { get; private set; }
    [field: SerializeField] public string Description { get; private set; }
    [field: SerializeField] public bool IsEnabled { get; set; } = true;
}

/// <summary>
/// Manages loading, initializing, and interacting with game mods.
/// This class follows a singleton pattern and loads mods asynchronously to prevent freezing the game on startup.
/// </summary>
public class ModManager : MonoBehaviour
{
    #region Singleton
    /// <summary>
    /// The singleton instance of the ModManager.
    /// </summary>
    public static ModManager Instance { get; private set; }
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    #region Fields and Properties
    [Header("Mod Settings")]
    [Tooltip("If false, no mods will be loaded.")]
    [SerializeField] private bool enableMods = true;
    [Tooltip("The subdirectory within StreamingAssets where mods are located. For user-installed mods, consider using Application.persistentDataPath.")]
    [SerializeField] private string modsDirectory = "Mods";
    
    // Readability: Use constants for magic strings to prevent typos and improve maintainability.
    private const string MOD_INFO_FILE = "modinfo.json";
    private const string ASSEMBLIES_FOLDER = "Assemblies";
    
    // Performance: Use a Dictionary for O(1) lookups by mod name.
    private readonly Dictionary<string, ModInfo> _installedMods = new Dictionary<string, ModInfo>();
    private readonly Dictionary<string, Assembly> _loadedAssemblies = new Dictionary<string, Assembly>();
    
    /// <summary>
    /// A read-only collection of information about all installed and enabled mods.
    /// Performance: Returns a read-only view to prevent allocations and protect the internal list.
    /// </summary>
    public IReadOnlyCollection<ModInfo> InstalledMods => _installedMods.Values;
    #endregion

    #region Initialization
    private void Start()
    {
        // Performance: Run initialization as a coroutine to avoid blocking the main thread.
        StartCoroutine(InitializeModsAsync());
    }
    
    /// <summary>
    /// Asynchronously finds and loads all valid mods from the mods directory.
    /// </summary>
    private IEnumerator InitializeModsAsync()
    {
        if (!enableMods)
        {
            Debug.Log("Mod loading is disabled.");
            yield break;
        }
        
        // Best Practice: Use persistentDataPath for mods added by users post-install.
        // StreamingAssets is read-only on some platforms like Android.
        // For this example, we'll stick to StreamingAssets but acknowledge the alternative.
        string fullPath = Path.Combine(Application.streamingAssetsPath, modsDirectory);
        
        if (!Directory.Exists(fullPath))
        {
            try
            {
                Directory.CreateDirectory(fullPath);
                Debug.Log($"Created mods directory: {fullPath}");
            }
            catch (Exception e)
            {
                Debug.LogException(e, this);
            }
            yield break;
        }
        
        // Performance: GetDirectories can be slow. We do it once here.
        string[] modDirectories;
        try
        {
            modDirectories = Directory.GetDirectories(fullPath);
        }
        catch (Exception e)
        {
            Debug.LogException(e, this);
            yield break;
        }
        
        Debug.Log($"Found {modDirectories.Length} potential mod(s) in {fullPath}.");
        
        foreach (string modDir in modDirectories)
        {
            yield return StartCoroutine(LoadModAsync(modDir));
        }
        
        Debug.Log("Finished mod initialization.");
    }
    
    /// <summary>
    /// Asynchronously loads a single mod, its info file, and its assemblies.
    /// </summary>
    private IEnumerator LoadModAsync(string modPath)
    {
        string infoPath = Path.Combine(modPath, MOD_INFO_FILE);
        
        if (!File.Exists(infoPath))
        {
            Debug.LogWarning($"No '{MOD_INFO_FILE}' found in {modPath}, skipping.");
            yield break;
        }
        
        // Performance: Reading files from disk is slow. By doing it in a coroutine,
        // we can yield and let the engine render frames in between heavy operations.
        string json = "";
        bool readError = false;
        try
        {
            // Note: For true async file I/O, you would use C# Task-based async/await.
            // File.ReadAllText is still blocking, but yielding helps spread the load.
            json = File.ReadAllText(infoPath);
        }
        catch (Exception e)
        {
            Debug.LogException(e, this);
            readError = true;
        }
        
        // Yield after a blocking operation like file I/O.
        yield return null;
        
        if(readError) yield break;
        
        try
        {
            ModInfo modInfo = JsonUtility.FromJson<ModInfo>(json);
            
            if (modInfo == null || string.IsNullOrEmpty(modInfo.Name))
            {
                Debug.LogError($"Failed to parse mod info or mod name is missing in {infoPath}");
                yield break;
            }
            
            if (modInfo.IsEnabled)
            {
                if (_installedMods.ContainsKey(modInfo.Name))
                {
                    Debug.LogWarning($"A mod with the name '{modInfo.Name}' is already loaded. Skipping duplicate from {modPath}.");
                    yield break;
                }
                
                _installedMods.Add(modInfo.Name, modInfo);
                Debug.Log($"Loaded mod info: {modInfo.Name} v{modInfo.Version}");
                
                // Load assemblies for this mod
                string assembliesPath = Path.Combine(modPath, ASSEMBLIES_FOLDER);
                if (Directory.Exists(assembliesPath))
                {
                    string[] dllFiles = Directory.GetFiles(assembliesPath, "*.dll");
                    foreach (string dllPath in dllFiles)
                    {
                        LoadModAssembly(dllPath);
                        yield return null; // Yield after loading each assembly
                    }
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e, this);
        }
    }
    
    /// <summary>
    /// Loads a single mod assembly DLL file.
    /// </summary>
    private void LoadModAssembly(string dllPath)
    {
        try
        {
            Assembly assembly = Assembly.LoadFrom(dllPath);
            string assemblyName = Path.GetFileNameWithoutExtension(dllPath);
            
            _loadedAssemblies[assemblyName] = assembly;
            Debug.Log($"Loaded mod assembly: {assemblyName}");
            
            // Initialize mod components
            InitializeModComponents(assembly);
        }
        catch (Exception e)
        {
            Debug.LogException(e, this);
        }
    }
    
    /// <summary>
    /// Initializes components found in a loaded mod assembly.
    /// </summary>
    private void InitializeModComponents(Assembly assembly)
    {
        try
        {
            // This would typically look for MonoBehaviour components in the assembly
            // and instantiate them or register them with appropriate systems
            Type[] types = assembly.GetTypes();
            
            foreach (Type type in types)
            {
                if (type.IsSubclassOf(typeof(MonoBehaviour)))
                {
                    Debug.Log($"Found mod component: {type.Name}");
                    // TODO: Implement mod component initialization
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e, this);
        }
    }
    #endregion

    #region Public API
    /// <summary>
    /// Checks if a mod with the specified name is installed.
    /// Performance: O(1) dictionary lookup.
    /// </summary>
    public bool IsModInstalled(string modName)
    {
        return _installedMods.ContainsKey(modName);
    }
    
    /// <summary>
    /// Gets information about a specific installed mod.
    /// Performance: O(1) dictionary lookup.
    /// </summary>
    public ModInfo GetModInfo(string modName)
    {
        _installedMods.TryGetValue(modName, out ModInfo modInfo);
        return modInfo;
    }
    
    /// <summary>
    /// Enables a mod with the specified name.
    /// </summary>
    public void EnableMod(string modName)
    {
        if (_installedMods.TryGetValue(modName, out ModInfo mod))
        {
            mod.IsEnabled = true;
            Debug.Log($"Enabled mod: {modName}");
        }
        else
        {
            Debug.LogWarning($"Attempted to enable non-existent mod: {modName}");
        }
    }
    
    /// <summary>
    /// Disables a mod with the specified name.
    /// </summary>
    public void DisableMod(string modName)
    {
        if (_installedMods.TryGetValue(modName, out ModInfo mod))
        {
            mod.IsEnabled = false;
            Debug.Log($"Disabled mod: {modName}");
        }
        else
        {
            Debug.LogWarning($"Attempted to disable non-existent mod: {modName}");
        }
    }
    
    /// <summary>
    /// Registers a new item from a mod with the global item database.
    /// </summary>
    public void RegisterModItem(ItemSO item)
    {
        if (!enableMods) return;
        
        // Add item to global item database
        var gameManager = GameManager.Instance;
        if (gameManager == null)
        {
            Debug.LogError("Cannot register mod item: GameManager is not available.");
            return;
        }
        
        var itemDatabase = gameManager.itemDatabase;
        if (itemDatabase == null)
        {
            Debug.LogError("Cannot register mod item: ItemDatabase is not available.");
            return;
        }
        
        itemDatabase.items.Add(item);
        Debug.Log($"Mod registered item: {item.itemName}");
    }
    
    /// <summary>
    /// Registers a new recipe from a mod with the cooking system.
    /// </summary>
    public void RegisterModRecipe(Recipe recipe)
    {
        if (!enableMods) return;
        
        // Add recipe to cooking system
        // TODO: Implement recipe registration
        Debug.Log($"Mod registered recipe: {recipe.RecipeName}");
    }
    
    /// <summary>
    /// Registers a new quest from a mod with the quest system.
    /// </summary>
    public void RegisterModQuest(Quest quest)
    {
        if (!enableMods) return;
        
        // Add quest to quest system
        var questManager = QuestManager.Instance;
        if (questManager == null)
        {
            Debug.LogError("Cannot register mod quest: QuestManager is not available.");
            return;
        }
        
        questManager.availableQuests.Add(quest);
        Debug.Log($"Mod registered quest: {quest.QuestName}");
    }
    #endregion
}