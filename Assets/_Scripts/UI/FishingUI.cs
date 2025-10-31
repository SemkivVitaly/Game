using UnityEngine;
using UnityEngine.UI;
using TMPro; // Use TextMeshPro for better text rendering
using System.Collections; // Required for Coroutines

public class FishingUI : MonoBehaviour
{
    // Enum for robust state management
    private enum FishingState
    {
        Idle,
        Fishing,
        FishBiting,
        Finished
    }

    [Header("UI Components")]
    [SerializeField] private GameObject fishingPanel;
    [SerializeField] private Slider fishingProgressSlider;
    [SerializeField] private TMP_Text fishNameText; // Changed to TMP_Text
    [SerializeField] private TMP_Text fishRarityText; // Changed to TMP_Text
    [SerializeField] private Button catchButton;
    [SerializeField] private Button cancelButton;

    [Header("Fishing Settings")]
    [SerializeField] private float minFishingTime = 5f;
    [SerializeField] private float maxFishingTime = 10f;
    [Tooltip("The percentage of the fishing duration when the fish starts biting.")]
    [SerializeField, Range(0.1f, 0.9f)] private float biteWindowStartPercentage = 0.7f;

    private FishingState currentState = FishingState.Idle;
    private Coroutine fishingCoroutine;

    private void Awake()
    {
        // Fail-fast validation for required components
        if (fishingPanel == null) Debug.LogError("Fishing Panel is not assigned.", this);
        if (fishingProgressSlider == null) Debug.LogError("Fishing Progress Slider is not assigned.", this);
        if (fishNameText == null) Debug.LogError("Fish Name Text is not assigned.", this);
        if (fishRarityText == null) Debug.LogError("Fish Rarity Text is not assigned.", this);
        if (catchButton == null) Debug.LogError("Catch Button is not assigned.", this);
        if (cancelButton == null) Debug.LogError("Cancel Button is not assigned.", this);

        // Add listeners
        catchButton.onClick.AddListener(OnCatchButtonClicked);
        cancelButton.onClick.AddListener(OnCancelButtonClicked);
    }

    private void Start()
    {
        fishingPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        // Clean up listeners to prevent memory leaks
        catchButton.onClick.RemoveListener(OnCatchButtonClicked);
        cancelButton.onClick.RemoveListener(OnCancelButtonClicked);
    }

    /// <summary>
    /// Starts the fishing minigame.
    /// </summary>
    public void StartFishing()
    {
        if (currentState != FishingState.Idle)
        {
            Debug.LogWarning("Cannot start fishing while another fishing session is in progress.");
            return;
        }

        fishingCoroutine = StartCoroutine(FishingCoroutine());
    }

    private IEnumerator FishingCoroutine()
    {
        // --- Setup Phase ---
        currentState = FishingState.Fishing;
        float fishingDuration = Random.Range(minFishingTime, maxFishingTime);
        float biteTime = fishingDuration * biteWindowStartPercentage;
        float elapsedTime = 0f;

        // Initialize UI
        fishingPanel.SetActive(true);
        fishingProgressSlider.value = 0f;
        fishNameText.text = "Unknown Fish";
        fishRarityText.text = "Common";

        // --- Fishing Phase ---
        while (elapsedTime < fishingDuration)
        {
            elapsedTime += Time.deltaTime;
            fishingProgressSlider.value = elapsedTime / fishingDuration;

            // Check if we entered the bite window
            if (currentState == FishingState.Fishing && elapsedTime >= biteTime)
            {
                currentState = FishingState.FishBiting;
                Debug.Log("A fish is biting! Press Catch now!");
                // Here you could trigger a visual/audio cue (e.g., screen shake, sound effect)
            }

            yield return null; // Wait for the next frame
        }

        // --- Timeout Phase ---
        // If the loop finishes, it means the player didn't catch the fish in time
        if (currentState != FishingState.Finished)
        {
            EndFishing(false); // Failed to catch
        }
    }

    private void EndFishing(bool success)
    {
        if (currentState == FishingState.Finished) return; // Prevent multiple calls

        currentState = FishingState.Finished;

        // Stop the coroutine if it's still running
        if (fishingCoroutine != null)
        {
            StopCoroutine(fishingCoroutine);
            fishingCoroutine = null;
        }

        if (success)
        {
            Debug.Log("Fish caught!");
            // TODO: Add fish to inventory, show success message
        }
        else
        {
            Debug.Log("The fish got away...");
            // TODO: Show failure message
        }

        fishingPanel.SetActive(false);
        currentState = FishingState.Idle; // Reset for the next attempt
    }

    private void OnCatchButtonClicked()
    {
        if (currentState == FishingState.FishBiting)
        {
            // Successfully caught the fish
            EndFishing(true);
        }
        else if (currentState == FishingState.Fishing)
        {
            // Pressed the button too early
            Debug.Log("Too early! You scared the fish away.");
            EndFishing(false);
        }
    }

    private void OnCancelButtonClicked()
    {
        if (currentState == FishingState.Fishing || currentState == FishingState.FishBiting)
        {
            EndFishing(false);
        }
    }
}