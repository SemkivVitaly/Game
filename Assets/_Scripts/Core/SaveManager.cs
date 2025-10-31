using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System;
using System.Collections;
using Unity.Netcode;
using BumStorane.Player;

#region --- Interfaces and Core Data Structures ---

[System.Serializable]
public class SaveData
{
    public List<SaveRecord> SaveRecords = new List<SaveRecord>();
}

[System.Serializable]
public class SaveRecord
{
    public string Key;
    public string JsonValue;
}

#endregion

#region --- Save Manager ---

public class SaveManager : NetworkBehaviour
{
    public static SaveManager Instance { get; private set; }

    private const string SAVE_FILE_NAME = "savegame.json";
    private readonly Dictionary<string, ISaveable> _saveableEntities = new Dictionary<string, ISaveable>();
    private Coroutine _autoSaveCoroutine;
    private float _autoSaveIntervalMinutes = 10f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            StartAutoSave();
        }
    }

    public void Register(ISaveable saveable)
    {
        string id = saveable.SaveID;
        if (string.IsNullOrEmpty(id))
        {
            Debug.LogError("ISaveable component has a null or empty SaveID.", (UnityEngine.Object)saveable);
            return;
        }
        if (!_saveableEntities.ContainsKey(id)) 
        {
             _saveableEntities.Add(id, saveable);
        }
    }

    public void Unregister(ISaveable saveable)
    {
        string id = saveable.SaveID;
        if (!string.IsNullOrEmpty(id) && _saveableEntities.ContainsKey(id))
        {
            _saveableEntities.Remove(id);
        }
    }

    public void SaveGame()
    {
        if (!IsServer)
        {
            Debug.LogWarning("SaveGame can only be called on the server/host.");
            return;
        }

        ShowSavingNotificationClientRpc(true);

        var saveData = new SaveData();
        foreach (var saveable in _saveableEntities.Values)
        {
            saveData.SaveRecords.Add(new SaveRecord
            {
                Key = saveable.SaveID,
                JsonValue = JsonUtility.ToJson(saveable.CaptureState())
            });
        }

        string path = Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME);
        try
        {
            string json = JsonUtility.ToJson(saveData, true);
            File.WriteAllText(path, json);
            Debug.Log($"Game saved successfully to {path}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save game to {path}. Error: {e.Message}");
        }
        finally
        {
             ShowSavingNotificationClientRpc(false);
        }
    }

    public void LoadGame()
    {
        // Загрузка также должна быть сервер-авторитетной
        if (!IsServer)
        {
            Debug.LogWarning("LoadGame can only be called on the server/host.");
            return;
        }

        string path = Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME);
        if (!File.Exists(path))
        {
            Debug.LogWarning("Save file not found. Cannot load game.");
            return;
        }

        try
        {
            string json = File.ReadAllText(path);
            SaveData saveData = JsonUtility.FromJson<SaveData>(json);

            ApplyLoadedData(saveData);

            Debug.Log($"Game loaded successfully from {path}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to load game from {path}. Error: {e.Message}");
        }
    }

    private void ApplyLoadedData(SaveData saveData)
    {
        var stateDictionary = new Dictionary<string, string>();
        foreach (var record in saveData.SaveRecords)
        {
            stateDictionary[record.Key] = record.JsonValue;
        }

        foreach (var saveable in _saveableEntities.Values)
        {
            if (stateDictionary.TryGetValue(saveable.SaveID, out string savedStateJson))
            {
                var state = JsonUtility.FromJson(savedStateJson, saveable.CaptureState().GetType());
                saveable.RestoreState(state);
            }
        }
    }

    [ClientRpc]
    private void ShowSavingNotificationClientRpc(bool isSaving)
    {
        // Здесь UI Manager должен показать или скрыть иконку сохранения
        // UIManager.Instance.ShowSavingIcon(isSaving);
        Debug.Log(isSaving ? "Saving game..." : "Save complete.");
    }

    #region Auto-Save
    public void SetAutoSaveInterval(float minutes)
    {
        _autoSaveIntervalMinutes = minutes;
        if (IsServer)
        {
            StartAutoSave(); // Перезапускаем корутину с новым интервалом
        }
    }

    private void StartAutoSave()
    {
        if (_autoSaveCoroutine != null)
        {
            StopCoroutine(_autoSaveCoroutine);
        }
        _autoSaveCoroutine = StartCoroutine(AutoSaveRoutine());
    }

    private IEnumerator AutoSaveRoutine()
    {
        while (true)
        {
            if (_autoSaveIntervalMinutes > 0)
            {
                yield return new WaitForSeconds(_autoSaveIntervalMinutes * 60);
                Debug.Log("Auto-saving game...");
                SaveGame();
            }
            else
            {
                // Если интервал 0 (отключено), ждем долго, чтобы не нагружать систему
                yield return new WaitForSeconds(60f); 
            }
        }
    }
    #endregion
}

#endregion

#region --- Example Implementation ---

[System.Serializable]
public class PlayerStatsData
{
    public float Health;
    public float Hygiene;
    public float BladderNeed;
    public float BowelsNeed;
    // и т.д.
}

public class PlayerStatsSaver : MonoBehaviour, ISaveable
{
    [SerializeField] private string _saveID = "PlayerStats";
    public string SaveID => _saveID;

    [SerializeField] private CharacterStats _characterStats;

    private void OnEnable()
    {
        // Регистрация только на сервере
        if (TryGetComponent<NetworkObject>(out var netObj) && netObj.IsOwner)
        {
             SaveManager.Instance?.Register(this);
        }
    }

    private void OnDisable()
    {
        if (TryGetComponent<NetworkObject>(out var netObj) && netObj.IsOwner)
        {
            SaveManager.Instance?.Unregister(this);
        }
    }

    private void Reset()
    {
        _characterStats = GetComponent<CharacterStats>();
    }

    public object CaptureState()
    {
        return new PlayerStatsData
        {
            Health = _characterStats.Health.Value,
            Hygiene = _characterStats.Hygiene.Value,
            BladderNeed = _characterStats.BladderNeed.Value,
            BowelsNeed = _characterStats.BowelsNeed.Value
        };
    }

    public void RestoreState(object state)
    {
        if (state is PlayerStatsData statsData)
        {
            // Важно: изменять NetworkVariable может только сервер!
            if (NetworkManager.Singleton.IsServer)
            {
                _characterStats.Health.Value = statsData.Health;
                _characterStats.Hygiene.Value = statsData.Hygiene;
                _characterStats.BladderNeed.Value = statsData.BladderNeed;
                _characterStats.BowelsNeed.Value = statsData.BowelsNeed;
            }
        }
    }
}

#endregion