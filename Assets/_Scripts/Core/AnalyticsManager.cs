using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Collections; /  / Required for Coroutines
using System; /  / Required for TimeSpan

 /  /  /  < summary > 
 /  /  / Data class for storing game analytics. Implements ISerializationCallbackReceiver
 /  /  / to allow dictionary serialization with Unity's JsonUtility.
 /  /  /  <  / summary > 
[Serializable]
public class GameAnalytics : ISerializationCallbackReceiver
{
     /  / Properties with private setters for better encapsulation.
    public int TotalPlayTime { get; set; } /  / In seconds
    public int SessionsPlayed { get; set; }
    public int ItemsCrafted { get; set; }
    public int MealsCooked { get; set; }
    public int QuestsCompleted { get; set; }
    public int AchievementsUnlocked { get; set; }
    public int Deaths { get; set; }
    public int EnemiesKilled { get; set; }
    public float MoneyEarned { get; set; }
    public int TotalItemsPickedUp { get; set; }

     /  / Dictionaries use 'int' as a key for performance and robustness.
     /  / They are not serialized directly by JsonUtility.
    [NonSerialized]
    public Dictionary < int, int > ItemsPickedUp = new Dictionary < int, int > ();
    [NonSerialized]
    public Dictionary < int, int > LocationsVisited = new Dictionary < int, int > ();

     /  / These lists are for serialization purposes only.
    [SerializeField] private List < int > itemsPickedUpKeys = new List < int > ();
    [SerializeField] private List < int > itemsPickedUpValues = new List < int > ();
    [SerializeField] private List < int > locationsVisitedKeys = new List < int > ();
    [SerializeField] private List < int > locationsVisitedValues = new List < int > ();

    public GameAnalytics() { }

     /  /  /  < summary > 
     /  /  / Creates a deep copy of the analytics data.
     /  /  /  <  / summary > 
    public GameAnalytics(GameAnalytics other)
    {
        TotalPlayTime = other.TotalPlayTime;
        SessionsPlayed = other.SessionsPlayed;
        ItemsCrafted = other.ItemsCrafted;
        MealsCooked = other.MealsCooked;
        QuestsCompleted = other.QuestsCompleted;
        AchievementsUnlocked = other.AchievementsUnlocked;
        Deaths = other.Deaths;
        EnemiesKilled = other.EnemiesKilled;
        MoneyEarned = other.MoneyEarned;
        TotalItemsPickedUp = other.TotalItemsPickedUp;
        ItemsPickedUp = new Dictionary < int, int > (other.ItemsPickedUp);
        LocationsVisited = new Dictionary < int, int > (other.LocationsVisited);
    }

    public void OnBeforeSerialize()
    {
        itemsPickedUpKeys.Clear();
        itemsPickedUpValues.Clear();
        foreach (var kvp in ItemsPickedUp)
        {
            itemsPickedUpKeys.Add(kvp.Key);
            itemsPickedUpValues.Add(kvp.Value);
        }

        locationsVisitedKeys.Clear();
        locationsVisitedValues.Clear();
        foreach (var kvp in LocationsVisited)
        {
            locationsVisitedKeys.Add(kvp.Key);
            locationsVisitedValues.Add(kvp.Value);
        }
    }

    public void OnAfterDeserialize()
    {
        ItemsPickedUp = new Dictionary < int, int > ();
        for (int i = 0; i < Mathf.Min(itemsPickedUpKeys.Count, itemsPickedUpValues.Count); i ++ )
        {
            ItemsPickedUp[itemsPickedUpKeys[i]] = itemsPickedUpValues[i];
        }

        LocationsVisited = new Dictionary < int, int > ();
        for (int i = 0; i < Mathf.Min(locationsVisitedKeys.Count, locationsVisitedValues.Count); i ++ )
        {
            LocationsVisited[locationsVisitedKeys[i]] = locationsVisitedValues[i];
        }
    }
}

 /  /  /  < summary > 
 /  /  / Manages tracking, saving, and loading of all game analytics data.
 /  /  /  <  / summary > 
public class AnalyticsManager : MonoBehaviour
{
#region Singleton
    public static AnalyticsManager Instance { get; private set; }
#endregion

#region Fields
    [Header("Analytics Settings")]
    [SerializeField] private bool enableAnalytics = true;
    [Tooltip("The interval in seconds to automatically save analytics data.")]
    [SerializeField] private float saveInterval = 300f; /  / 5 minutes

    private GameAnalytics _analytics = new GameAnalytics();
    private float _sessionStartTime;
    private bool _isDirty; /  / Flag to save file writes only when data has changed.
    private const string AnalyticsFileName = "analytics.json";
    private string _analyticsFilePath;
#endregion

#region Unity Lifecycle Methods
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus &  & enableAnalytics)
        {
            SaveAnalytics();
        }
    }

    private void OnApplicationQuit()
    {
        if (enableAnalytics)
        {
            EndSession();
            SaveAnalytics();
        }
    }
#endregion

#region Public API - Tracking
    public void TrackItemPickedUp(int itemID)
    {
        if (!enableAnalytics) return;
        TrackCountInDictionary(_analytics.ItemsPickedUp, itemID);
        _analytics.TotalItemsPickedUp ++;
        _isDirty = true;
    }

    public void TrackItemCrafted() =  > TrackSimpleMetric(() =  > _analytics.ItemsCrafted ++ );
    public void TrackMealCooked() =  > TrackSimpleMetric(() =  > _analytics.MealsCooked ++ );
    public void TrackQuestCompleted() =  > TrackSimpleMetric(() =  > _analytics.QuestsCompleted ++ );
    public void TrackAchievementUnlocked() =  > TrackSimpleMetric(() =  > _analytics.AchievementsUnlocked ++ );
    public void TrackPlayerDeath() =  > TrackSimpleMetric(() =  > _analytics.Deaths ++ );
    public void TrackEnemyKilled() =  > TrackSimpleMetric(() =  > _analytics.EnemiesKilled ++ );

    public void TrackMoneyEarned(float amount)
    {
        if (!enableAnalytics |  | amount <= 0) return;
        _analytics.MoneyEarned +  = amount;
        _isDirty = true;
    }

    public void TrackLocationVisited(int locationID)
    {
        if (!enableAnalytics) return;
        TrackCountInDictionary(_analytics.LocationsVisited, locationID);
        _isDirty = true;
    }
#endregion

#region Public API - Data Access
     /  /  /  < summary > Gets a deep copy of the current analytics data to prevent external modification. <  / summary > 
    public GameAnalytics GetAnalyticsCopy() =  > new GameAnalytics(_analytics);

     /  /  /  < summary > Gets the total play time formatted as HH:MM:SS. <  / summary > 
    public string GetPlayTimeFormatted()
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(_analytics.TotalPlayTime);
        return $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
    }

    public int GetTotalItemsPickedUp() =  > _analytics.TotalItemsPickedUp;
#endregion

#region Private Methods
    private void Initialize()
    {
        _analyticsFilePath = Path.Combine(Application.persistentDataPath, AnalyticsFileName);
        LoadAnalytics();
        StartNewSession();
        if (enableAnalytics)
        {
            StartCoroutine(PeriodicSaveRoutine());
        }
    }

    private void StartNewSession()
    {
        _sessionStartTime = Time.time;
        _analytics.SessionsPlayed ++;
        _isDirty = true;
    }

    private void EndSession()
    {
        float sessionDuration = Time.time - _sessionStartTime;
        _analytics.TotalPlayTime +  = Mathf.RoundToInt(sessionDuration);
        _isDirty = true;
    }

    private void TrackSimpleMetric(Action incrementAction)
    {
        if (!enableAnalytics) return;
        incrementAction();
        _isDirty = true;
    }

    private void TrackCountInDictionary < TKey > (Dictionary < TKey, int > dict, TKey key)
    {
        if (dict.TryGetValue(key, out int currentCount))
        {
            dict[key] = currentCount + 1;
        }
        else
        {
            dict[key] = 1;
        }
    }

    private IEnumerator PeriodicSaveRoutine()
    {
        var wait = new WaitForSeconds(saveInterval);
        while (true)
        {
            yield return wait;
            if (enableAnalytics) SaveAnalytics();
        }
    }

    private void SaveAnalytics()
    {
        if (!_isDirty) return;

        string json = JsonUtility.ToJson(_analytics, false);

        try
        {
            File.WriteAllText(_analyticsFilePath, json);
            _isDirty = false; /  / Reset dirty flag only on successful save.
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save analytics to {_analyticsFilePath}: {e.Message}");
        }
    }

    private void LoadAnalytics()
    {
        if (!File.Exists(_analyticsFilePath)) return;

        try
        {
            string json = File.ReadAllText(_analyticsFilePath);
            _analytics = JsonUtility.FromJson < GameAnalytics > (json) ?? new GameAnalytics();
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to load analytics from {_analyticsFilePath}: {e.Message}");
            _analytics = new GameAnalytics(); /  / Start with fresh data on load failure.
        }
    }
#endregion
}