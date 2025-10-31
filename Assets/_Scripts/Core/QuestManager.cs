using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[System.Serializable]
public class Quest
{
    [field: SerializeField] public string QuestName { get; private set; }
    [field: SerializeField] public string QuestDescription { get; private set; }
    [field: SerializeField] public int QuestID { get; private set; }
    [field: SerializeField] public List<QuestObjective> Objectives { get; private set; } = new List<QuestObjective>();

    public bool IsCompleted { get; private set; }

    public void CompleteQuest()
    {
        IsCompleted = true;
    }

    /// <summary>
    /// Checks if all objectives for this quest are completed.
    /// </summary>
    public bool AreAllObjectivesComplete() => Objectives.All(o => o.IsCompleted);
}

[System.Serializable]
public class QuestObjective
{
    [field: SerializeField] public string ObjectiveID { get; private set; } // Unique identifier for the objective
    [field: SerializeField] public string ObjectiveDescription { get; private set; }
    [field: SerializeField] public ObjectiveType ObjectiveType { get; private set; }
    [field: SerializeField] public int RequiredAmount { get; private set; }

    public int CurrentAmount { get; private set; }
    public bool IsCompleted { get; private set; }

    /// <summary>
    /// Increments the progress of the objective.
    /// </summary>
    /// <param name="amount">The amount to add to the current progress.</param>
    /// <returns>True if the objective was just completed, false otherwise.</returns>
    public bool IncrementProgress(int amount)
    {
        if (IsCompleted) return false;

        CurrentAmount = Mathf.Min(CurrentAmount + amount, RequiredAmount);

        if (CurrentAmount >= RequiredAmount)
        {
            IsCompleted = true;
            return true;
        }

        return false;
    }
}

public enum ObjectiveType
{
    CollectItem,
    CookItem,
    TalkToNPC,
    VisitLocation,
    KillEnemy,
    LevelUpSkill
}

public class QuestManager : MonoBehaviour
{
    [Header("Quest Data")]
    public List<Quest> availableQuests = new List<Quest>();
    // Dictionaries provide O(1) lookup, which is much faster than List.Find (O(n)).
    private Dictionary<int, Quest> _activeQuests = new Dictionary<int, Quest>();
    private Dictionary<int, Quest> _completedQuests = new Dictionary<int, Quest>();

    public IReadOnlyDictionary<int, Quest> ActiveQuests => _activeQuests;
    public IReadOnlyDictionary<int, Quest> CompletedQuests => _completedQuests;

    // The 'event' keyword encapsulates the delegate, preventing external invocation or overwriting.
    public event System.Action<Quest> OnQuestStarted;
    public event System.Action<Quest> OnQuestCompleted;
    public event System.Action<Quest, QuestObjective> OnObjectiveCompleted;

    public void StartQuest(Quest quest)
    {
        if (quest == null || _activeQuests.ContainsKey(quest.QuestID) || _completedQuests.ContainsKey(quest.QuestID))
        {
            return;
        }

        _activeQuests.Add(quest.QuestID, quest);
        OnQuestStarted?.Invoke(quest);
        Debug.Log($"Started quest: {quest.QuestName}");
    }

    public void CompleteQuest(Quest quest)
    {
        if (quest == null || !_activeQuests.ContainsKey(quest.QuestID))
        {
            return;
        }

        quest.CompleteQuest();
        _activeQuests.Remove(quest.QuestID);
        _completedQuests.Add(quest.QuestID, quest);
        OnQuestCompleted?.Invoke(quest);
        Debug.Log($"Completed quest: {quest.QuestName}");
    }

    public void UpdateObjectiveProgress(int questID, string objectiveID, int amount = 1)
    {
        if (!_activeQuests.TryGetValue(questID, out Quest quest)) return;

        QuestObjective objective = quest.Objectives.FirstOrDefault(o => o.ObjectiveID == objectiveID);
        if (objective == null || objective.IsCompleted) return;

        // Delegate progress update to the objective itself.
        bool justCompleted = objective.IncrementProgress(amount);

        if (justCompleted)
        {
            OnObjectiveCompleted?.Invoke(quest, objective);
            Debug.Log($"Completed objective: {objective.ObjectiveDescription}");

            // Check if the entire quest is now complete.
            if (quest.AreAllObjectivesComplete())
            {
                CompleteQuest(quest);
            }
        }
    }

    // Utility methods now use efficient dictionary lookups.
    public bool IsQuestActive(int questID)
    {
        return _activeQuests.ContainsKey(questID);
    }

    public bool IsQuestCompleted(int questID)
    {
        return _completedQuests.ContainsKey(questID);
    }
}