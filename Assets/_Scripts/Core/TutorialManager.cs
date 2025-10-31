using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

// The TutorialStep and TutorialTrigger definitions remain the same.
// It's good practice to keep them in a separate file if they are used by multiple scripts.

[System.Serializable]
public class TutorialStep
{
    public string title;
    [TextArea(3, 10)]
    public string description;
    public TutorialTrigger trigger;
    // The isCompleted flag is no longer needed with a linear progression model
    // tracked by a single index.
}

public enum TutorialTrigger
{
    GameStart,
    FirstInteraction,
    FirstItemCollected,
    FirstItemEquipped,
    FirstCooking,
    FirstCustomerServed,
    FirstDayComplete
}

// By using a ScriptableObject, we decouple the tutorial data from the scene and the manager's logic.
// Designers can create and edit tutorial flows as assets without touching code.
[CreateAssetMenu(fileName = "NewTutorialData", menuName = "Tutorial/Tutorial Data")]
public class TutorialData : ScriptableObject
{
    public List<TutorialStep> steps = new List<TutorialStep>();
}


public class TutorialManager : MonoBehaviour
{
    [Header("Data")]
    [Tooltip("The ScriptableObject containing the tutorial steps.")]
    [SerializeField] private TutorialData tutorialData;

    [Header("Settings")]
    [Tooltip("Can be controlled by a game settings menu (e.g., SettingsManager).")]
    [SerializeField] private bool isTutorialEnabled = true;

    [Header("Events")]
    [Tooltip("Fired when a new tutorial step should be displayed. Passes (title, description).")]
    public UnityEvent<string, string> OnShowTutorialStep;
    [Tooltip("Fired when the entire tutorial is completed.")]
    public UnityEvent OnTutorialComplete;

    private int _currentStepIndex = 0;
    private const string TutorialSaveKey = "TutorialProgress";

    /// <summary>
    /// Returns true if the tutorial system is enabled and not yet completed.
    /// </summary>
    public bool IsTutorialActive => isTutorialEnabled && _currentStepIndex < tutorialData.steps.Count;

    private void Awake()
    {
        if (tutorialData == null || tutorialData.steps.Count == 0)
        {
            Debug.LogWarning("TutorialData is not assigned or has no steps. Disabling manager.");
            isTutorialEnabled = false;
            return;
        }

        LoadProgress();
    }

    private void Start()
    {
        // The tutorial can be started by another manager (e.g., GameManager) or automatically.
        // Here, we trigger the first step if it's a GameStart trigger.
        if (IsTutorialActive && tutorialData.steps[_currentStepIndex].trigger == TutorialTrigger.GameStart)
        {
            ShowCurrentStep();
        }
    }

    /// <summary>
    /// Attempts to advance the tutorial if the provided trigger matches the current step's trigger.
    /// </summary>
    /// <param name="trigger">The trigger to check.</param>
    public void CompleteStep(TutorialTrigger trigger)
    {
        if (!IsTutorialActive) return;

        // Enforce linear progression: only the trigger for the CURRENT step is accepted.
        if (tutorialData.steps[_currentStepIndex].trigger == trigger)
        {
            AdvanceToNextStep();
        }
    }

    private void AdvanceToNextStep()
    {
        _currentStepIndex++;
        SaveProgress();

        if (_currentStepIndex >= tutorialData.steps.Count)
        {
            // Tutorial is finished
            Debug.Log("Tutorial complete!");
            OnTutorialComplete?.Invoke();
        }
        else
        {
            ShowCurrentStep();
        }
    }

    private void ShowCurrentStep()
    {
        if (!IsTutorialActive) return;

        TutorialStep currentStep = tutorialData.steps[_currentStepIndex];
        OnShowTutorialStep?.Invoke(currentStep.title, currentStep.description);
    }

    private void SaveProgress()
    {
        PlayerPrefs.SetInt(TutorialSaveKey, _currentStepIndex);
        PlayerPrefs.Save();
    }

    private void LoadProgress()
    {
        _currentStepIndex = PlayerPrefs.GetInt(TutorialSaveKey, 0);
    }

    /// <summary>
    /// Allows external systems like a settings menu to enable or disable the tutorial.
    /// </summary>
    public void SetTutorialEnabled(bool isEnabled)
    {
        isTutorialEnabled = isEnabled;
    }
}