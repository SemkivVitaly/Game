using UnityEngine;

/// <summary>
/// Defines the different types of restaurant stations available in the game.
/// </summary>
public enum StationType
{
    CookingStation,
    FryingStation,
    GrillingStation,
    BakingStation,
    MixingStation,
    ServingStation
}

/// <summary>
/// Manages the state and interaction logic for a restaurant station.
/// This component requires an AudioSource to play sound effects.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class RestaurantStation : MonoBehaviour, IInteractable
{
    [Header("Station Settings")]
    [Tooltip("The type of this station, used for game logic.")]
    [SerializeField] private StationType stationType;
    [Tooltip("The display name for this station, shown in the UI.")]
    [SerializeField] private string stationName = "Restaurant Station";
    [Tooltip("Is the station currently unlocked and usable?")]
    [SerializeField] private bool isUnlocked = true;
    [Tooltip("The restaurant level required to unlock this station.")]
    [SerializeField] private int requiredLevel = 1;

    [Header("Station Components")]
    [Tooltip("The particle effect to play when the station is used.")]
    [SerializeField] private ParticleSystem workEffect;
    [Tooltip("The sound effect to play when the station is used.")]
    [SerializeField] private AudioClip workSound;

    [Header("Dependencies")]
    [Tooltip("Reference to the main Restaurant Manager.")]
    [SerializeField] private RestaurantManager restaurantManager;

    // Cached components
    private AudioSource _audioSource;

    #region Unity Lifecycle Methods

    private void Awake()
    {
        // Cache components in Awake for reliability.
        // GetComponent is guaranteed to find an AudioSource due to [RequireComponent].
        _audioSource = GetComponent<AudioSource>();

        // Validate dependencies to catch setup errors early.
        if (restaurantManager == null)
        {
            Debug.LogError($"[RestaurantStation] RestaurantManager is not assigned on {gameObject.name}. Please assign it in the Inspector.", this);
        }
    }

    #endregion

    #region IInteractable Implementation

    /// <summary>
    /// Gets the text prompt to display to the player for interaction.
    /// </summary>
    /// <returns>A string describing the available interaction.</returns>
    public string GetInteractionPrompt()
    {
        // Use C# string interpolation syntax.
        return isUnlocked ? $"Use {stationName}" : $"Unlock {stationName} (Level {requiredLevel} required)";
    }

    /// <summary>
    /// Handles the player's interaction with this station.
    /// </summary>
    /// <param name="interactor">The player component that initiated the interaction.</param>
    public void Interact(PlayerInteraction interactor)
    {
        if (isUnlocked)
        {
            UseStation(interactor);
            return; // Use a guard clause to exit early.
        }

        // Attempt to unlock the station if it's currently locked.
        TryUnlockStation();
    }

    #endregion

    #region Private Logic Methods

    private void TryUnlockStation()
    {
        // Ensure manager and its data exist before attempting to access them.
        if (restaurantManager != null && restaurantManager.restaurantData != null && (int)restaurantManager.restaurantData.level >= requiredLevel)
        {
            UnlockStation();
        }
        else
        {
            // Optional: Provide feedback that the player doesn't meet requirements.
            Debug.Log($"{stationName} cannot be unlocked yet. Required level: {requiredLevel}.");
        }
    }

    private void UseStation(PlayerInteraction interactor)
    {
        Debug.Log($"Using {stationName}");

        // Play visual and audio feedback.
        if (workEffect != null)
        {
            workEffect.Play();
        }

        if (workSound != null)
        {
            // _audioSource is guaranteed to be non-null due to Awake setup.
            _audioSource.PlayOneShot(workSound);
        }

        // In a real implementation, you would trigger gameplay logic here,
        // such as opening the appropriate UI for this station type.
    }

    private void UnlockStation()
    {
        isUnlocked = true;
        Debug.Log($"{stationName} has been unlocked!");
        // Optional: Play an unlock effect/sound.
    }

    #endregion

    #region Public Properties (Getters)

    public StationType StationType => stationType;
    public string StationName => stationName;
    public bool IsUnlocked => isUnlocked;

    #endregion
}