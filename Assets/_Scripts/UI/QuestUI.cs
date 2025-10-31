using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class QuestUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject questPanel;
    [SerializeField] private Transform questContainer;
    [SerializeField] private GameObject questItemPrefab;
    [SerializeField] private Button closeButton;
    
    [Header("References")]
    [SerializeField] private QuestManager questManager;
    
    // Object pools for performance optimization
    private readonly List<QuestItemUI> _questItemPool = new List<QuestItemUI>();
    private readonly List<QuestItemUI> _activeQuestItems = new List<QuestItemUI>();
    
    private void Awake()
    {
        // Centralized validation for critical dependencies
        if (questPanel == null) Debug.LogError("Quest Panel is not assigned.", this);
        if (questContainer == null) Debug.LogError("Quest Container is not assigned.", this);
        if (questItemPrefab == null) Debug.LogError("Quest Item Prefab is not assigned.", this);
        if (questItemPrefab.GetComponent<QuestItemUI>() == null) 
            Debug.LogError("Quest Item Prefab is missing the QuestItemUI component.", this);
        if (closeButton == null) Debug.LogError("Close Button is not assigned.", this);
    }
    
    private void OnEnable()
    {
        // Subscribe to events for robust event handling
        if (questManager != null)
        {
            // TODO: Subscribe to quest events when they're implemented
        }
        
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(HideQuests);
        }
    }
    
    private void OnDisable()
    {
        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(HideQuests);
        }
    }
    
    private void Start()
    {
        // Find QuestManager if not assigned
        if (questManager == null)
            questManager = FindObjectOfType<QuestManager>();
            
        InitializeQuestUI();
    }
    
    private void InitializeQuestUI()
    {
        if (questContainer == null || questItemPrefab == null) return;
        
        // Initially hide quest panel
        questPanel?.SetActive(false);
    }
    
    /// <summary>
    /// Refreshes the quest list using an object pool to avoid Instantiate/Destroy calls.
    /// </summary>
    private void UpdateQuestUI()
    {
        if (questManager == null || questContainer == null || questItemPrefab == null) return;
        
        // 1. Deactivate all active items and return them to the pool
        foreach (QuestItemUI item in _activeQuestItems)
        {
            item.gameObject.SetActive(false);
            _questItemPool.Add(item);
        }
        _activeQuestItems.Clear();
        
        // 2. Create items for active quests using object pooling
        if (questManager.ActiveQuests != null)
        {
            foreach (var quest in questManager.ActiveQuests.Values)
            {
                QuestItemUI questItem = GetQuestItemFromPool();
                questItem.Setup(quest);
                questItem.gameObject.SetActive(true);
                _activeQuestItems.Add(questItem);
            }
        }
    }
    
    private QuestItemUI GetQuestItemFromPool()
    {
        QuestItemUI item;
        if (_questItemPool.Count > 0)
        {
            // Reuse from pool
            item = _questItemPool[0];
            _questItemPool.RemoveAt(0);
        }
        else
        {
            // Instantiate a new one if pool is empty
            GameObject questObject = Instantiate(questItemPrefab, questContainer);
            item = questObject.GetComponent<QuestItemUI>();
        }
        return item;
    }
    
    // UI control methods
    public void ShowQuests()
    {
        questPanel?.SetActive(true);
        UpdateQuestUI();
    }
    
    public void HideQuests()
    {
        questPanel?.SetActive(false);
    }
    
    public void ToggleQuests()
    {
        if (questPanel != null)
        {
            if (questPanel.activeSelf)
            {
                HideQuests();
            }
            else
                ShowQuests();
        }
    }
}

// UI component for individual quest items
public class QuestItemUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Text questNameText; // Using standard Unity UI Text
    [SerializeField] private Text questDescriptionText; // Using standard Unity UI Text
    [SerializeField] private Text questStatusText; // Using standard Unity UI Text
    [SerializeField] private Image background;
    [SerializeField] private Transform objectivesContainer;
    [SerializeField] private GameObject objectiveItemPrefab;
    
    [Header("Colors")]
    [SerializeField] private Color completedColor = Color.green;
    [SerializeField] private Color inProgressColor = Color.white;
    
    // Object pools for objective items
    private readonly List<ObjectiveItemUI> _objectiveItemPool = new List<ObjectiveItemUI>();
    private readonly List<ObjectiveItemUI> _activeObjectiveItems = new List<ObjectiveItemUI>();
    
    private Quest quest;
    
    private void Awake()
    {
        // Validate dependencies for this component
        if (objectiveItemPrefab != null && objectiveItemPrefab.GetComponent<ObjectiveItemUI>() == null)
        {
            Debug.LogError("Objective Item Prefab is missing the ObjectiveItemUI component.", this);
        }
    }
    
    public void Setup(Quest quest)
    {
        this.quest = quest;
        
        if (questNameText != null)
            questNameText.text = quest.QuestName;
            
        if (questDescriptionText != null)
            questDescriptionText.text = quest.QuestDescription;
            
        if (questStatusText != null)
            questStatusText.text = quest.IsCompleted ? "Completed" : "In Progress";
        
        if (background != null)
        {
            background.color = quest.IsCompleted ? completedColor : inProgressColor;
        }
        
        CreateObjectiveItems();
    }
    
    private void CreateObjectiveItems()
    {
        if (objectivesContainer == null || objectiveItemPrefab == null) return;
        
        // 1. Deactivate all active objective items and return to pool
        foreach (ObjectiveItemUI item in _activeObjectiveItems)
        {
            item.gameObject.SetActive(false);
            _objectiveItemPool.Add(item);
        }
        _activeObjectiveItems.Clear();
        
        // 2. Create new objective items using object pooling
        if (quest != null && quest.Objectives != null)
        {
            foreach (var objective in quest.Objectives)
            {
                ObjectiveItemUI objectiveItem = GetObjectiveItemFromPool();
                objectiveItem.Setup(objective);
                objectiveItem.gameObject.SetActive(true);
                _activeObjectiveItems.Add(objectiveItem);
            }
        }
    }
    
    private ObjectiveItemUI GetObjectiveItemFromPool()
    {
        ObjectiveItemUI item;
        if (_objectiveItemPool.Count > 0)
        {
            // Reuse from pool
            item = _objectiveItemPool[0];
            _objectiveItemPool.RemoveAt(0);
        }
        else
        {
            // Instantiate a new one if pool is empty
            GameObject objectiveObject = Instantiate(objectiveItemPrefab, objectivesContainer);
            item = objectiveObject.GetComponent<ObjectiveItemUI>();
        }
        return item;
    }
}

// UI component for individual objective items
public class ObjectiveItemUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Text objectiveDescriptionText; // Using standard Unity UI Text
    [SerializeField] private Text objectiveProgressText; // Using standard Unity UI Text
    
    [Header("Colors")]
    [SerializeField] private Color completedColor = Color.green;
    [SerializeField] private Color inProgressColor = Color.white;
    
    public void Setup(QuestObjective objective)
    {
        if (objectiveDescriptionText != null)
        {
            objectiveDescriptionText.text = objective.ObjectiveDescription;
            objectiveDescriptionText.color = objective.IsCompleted ? completedColor : inProgressColor;
        }
        
        if (objectiveProgressText != null)
        {
            objectiveProgressText.text = $"{objective.CurrentAmount}/{objective.RequiredAmount}";
            objectiveProgressText.color = objective.IsCompleted ? completedColor : inProgressColor;
        }
    }
}
