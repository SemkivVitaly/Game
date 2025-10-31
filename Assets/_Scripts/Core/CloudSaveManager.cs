using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using System.Text;

// A wrapper class for our entire save data structure to make it JSON-friendly.
[System.Serializable]
public class GameSaveData
{
    public long timestamp;
    public Dictionary<string, string> savedEntities = new Dictionary<string, string>();
}

public class CloudSaveManager : MonoBehaviour
{
    #region Singleton
    // A robust, lazy-loaded Singleton pattern.
    public static CloudSaveManager Instance { get; private set; }
    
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

    #region Inspector Fields
    [Header("Cloud Settings")]
    [SerializeField] private bool enableCloudSave = false;
    [SerializeField] private string saveURL = "https://your-game-api.com/save";
    [SerializeField] private string loadURL = "https://your-game-api.com/load";
    [Tooltip("Interval in seconds for auto-saving.")]
    [SerializeField] private float saveInterval = 300f; // 5 minutes
    
    [Header("Authentication")]
    [SerializeField] private bool requireAuthentication = true;
    #endregion

    #region Private Fields
    // Using const for magic strings prevents typos and improves maintainability.
    private const string PlayerIdKey = "PlayerID";
    private const string AuthTokenKey = "AuthToken";
    private string _playerID = "";
    private string _authToken = "";
    private bool _isBusy = false; // Single flag to prevent concurrent operations.
    
    // A list of all objects that need to be saved.
    private readonly List<ISaveable> _saveableEntities = new List<ISaveable>();
    #endregion

    #region Unity Lifecycle
    private void Start()
    {
        LoadAuthenticationData();
        if (enableCloudSave)
        {
            StartCoroutine(AutoSaveRoutine());
        }
    }
    #endregion

    #region Public API
    public void SetCredentials(string playerID, string authToken)
    {
        _playerID = playerID;
        _authToken = authToken;
        SaveAuthenticationData();
    }
    
    public void Register(ISaveable entity)
    {
        if (!_saveableEntities.Contains(entity))
        {
            _saveableEntities.Add(entity);
        }
    }
    
    public void Unregister(ISaveable entity)
    {
        _saveableEntities.Remove(entity);
    }
    
    public void ManualSaveToCloud()
    {
        if (!IsReadyForOperation()) return;
        StartCoroutine(SaveRoutine());
    }
    
    public void ManualLoadFromCloud()
    {
        if (!IsReadyForOperation()) return;
        StartCoroutine(LoadRoutine());
    }
    #endregion

    #region Save/Load Logic
    private string CaptureGameStateAsJson()
    {
        var saveData = new GameSaveData
        {
            timestamp = new System.DateTimeOffset(System.DateTime.UtcNow).ToUnixTimeSeconds()
        };
        
        foreach (var entity in _saveableEntities)
        {
            // We store the state as a JSON string within the main JSON object.
            // This avoids issues with JsonUtility not supporting polymorphism directly.
            string entityStateJson = JsonUtility.ToJson(entity.CaptureState());
            saveData.savedEntities[entity.SaveID] = entityStateJson;
        }
        
        return JsonUtility.ToJson(saveData);
    }
    
    private void RestoreGameStateFromJson(string jsonData)
    {
        var saveData = JsonUtility.FromJson<GameSaveData>(jsonData);
        if (saveData?.savedEntities == null)
        {
            Debug.LogError("Failed to parse save data.");
            return;
        }
        
        foreach (var entity in _saveableEntities)
        {
            if (saveData.savedEntities.TryGetValue(entity.SaveID, out string entityStateJson))
            {
                entity.RestoreState(entityStateJson);
            }
            else
            {
                Debug.LogWarning($"No save data found for entity: {entity.SaveID}");
            }
        }
    }
    
    private bool IsReadyForOperation()
    {
        if (!enableCloudSave)
        {
            Debug.LogWarning("Cloud save is disabled.");
            return false;
        }
        
        if (requireAuthentication && string.IsNullOrEmpty(_authToken))
        {
            Debug.LogWarning("Cannot perform operation: Not authenticated.");
            return false;
        }
        
        if (_isBusy)
        {
            Debug.LogWarning("Cannot perform operation: Manager is busy.");
            return false;
        }
        
        return true;
    }
    #endregion

    #region Coroutines
    private IEnumerator AutoSaveRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(saveInterval);
            if (IsReadyForOperation())
            {
                StartCoroutine(SaveRoutine());
            }
        }
        // ReSharper disable once IteratorNeverReturns
    }
    
    private IEnumerator SaveRoutine()
    {
        _isBusy = true;
        Debug.Log("Starting cloud save...");
        
        string localSaveData = CaptureGameStateAsJson();
        if (string.IsNullOrEmpty(localSaveData))
        {
            Debug.LogWarning("No save data to upload.");
            _isBusy = false;
            yield break;
        }
        
        // Prepare form data
        WWWForm form = new WWWForm();
        form.AddField(PlayerIdKey, _playerID);
        form.AddField(AuthTokenKey, _authToken);
        form.AddField("saveData", localSaveData);
        form.AddField("timestamp", System.DateTime.UtcNow.ToString("o"));
        
        // Send request
        using (UnityWebRequest request = UnityWebRequest.Post(saveURL, form))
        {
            yield return request.SendWebRequest();
            
            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Save uploaded successfully.");
                NotificationSystem.Instance?.ShowNotification(
                    "Игра сохранена в облаке!",
                    "Прогресс игры сохранен на сервере",
                    NotificationSystem.NotificationType.Success,
                    3f
                );
            }
            else
            {
                Debug.LogError("Failed to upload save: " + request.error);
                NotificationSystem.Instance?.ShowNotification(
                    "Ошибка сохранения!",
                    "Не удалось сохранить игру в облаке",
                    NotificationSystem.NotificationType.Error,
                    3f
                );
            }
        }
        
        _isBusy = false;
    }
    
    private IEnumerator LoadRoutine()
    {
        _isBusy = true;
        Debug.Log("Starting cloud load...");
        
        // Prepare form data
        WWWForm form = new WWWForm();
        form.AddField(PlayerIdKey, _playerID);
        form.AddField(AuthTokenKey, _authToken);
        
        // Send request
        using (UnityWebRequest request = UnityWebRequest.Post(loadURL, form))
        {
            yield return request.SendWebRequest();
            
            if (request.result == UnityWebRequest.Result.Success)
            {
                string cloudData = request.downloadHandler.text;
                if (!string.IsNullOrEmpty(cloudData))
                {
                    RestoreGameStateFromJson(cloudData);
                    Debug.Log("Save loaded successfully from cloud.");
                    NotificationSystem.Instance?.ShowNotification(
                        "Игра загружена из облака!",
                        "Прогресс игры восстановлен с сервера",
                        NotificationSystem.NotificationType.Success,
                        3f
                    );
                }
                else
                {
                    Debug.LogWarning("No cloud save data found.");
                }
            }
            else
            {
                Debug.LogError("Failed to load save: " + request.error);
                NotificationSystem.Instance?.ShowNotification(
                    "Ошибка загрузки!",
                    "Не удалось загрузить игру из облака",
                    NotificationSystem.NotificationType.Error,
                    3f
                );
            }
        }
        
        _isBusy = false;
    }
    #endregion

    #region Authentication
    private void LoadAuthenticationData()
    {
        if (PlayerPrefs.HasKey(PlayerIdKey))
        {
            _playerID = PlayerPrefs.GetString(PlayerIdKey);
        }
        
        if (PlayerPrefs.HasKey(AuthTokenKey))
        {
            _authToken = PlayerPrefs.GetString(AuthTokenKey);
        }
    }
    
    private void SaveAuthenticationData()
    {
        PlayerPrefs.SetString(PlayerIdKey, _playerID);
        PlayerPrefs.SetString(AuthTokenKey, _authToken);
        PlayerPrefs.Save();
    }
    #endregion
}