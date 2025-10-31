using UnityEngine;
using System;

/// <summary>
/// Handles all player input and broadcasts events to other systems.
/// This manager is a singleton and persists across scene loads.
/// It uses string-based actions that should be configured in Unity's Input Manager.
/// </summary>
public class InputManager : MonoBehaviour
{
    #region Singleton

    public static InputManager Instance { get; private set; }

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

    #region Events

    // Systems can subscribe to these events to be notified of input.
    // Example Usage (in another script): 
    // private void OnEnable() { InputManager.OnPauseToggled += HandlePause; }
    // private void OnDisable() { InputManager.OnPauseToggled -= HandlePause; }
    public static event Action OnPauseToggled;
    public static event Action OnMapToggled;
    public static event Action OnInventoryToggled;
    public static event Action OnCharacterSheetToggled;
    public static event Action OnQuestLogToggled;
    public static event Action OnCraftingMenuToggled;

    #endregion

    #region Input Settings

    [Header("Input Action Names")]
    [Tooltip("Name of the action in the legacy Input Manager for toggling the pause menu.")]
    [SerializeField] private string pauseActionName = "Cancel"; // Default is "Escape" key
    [SerializeField] private string mapActionName = "ToggleMap";
    [SerializeField] private string inventoryActionName = "ToggleInventory";
    [SerializeField] private string characterSheetActionName = "ToggleCharacterSheet";
    [SerializeField] private string questLogActionName = "ToggleQuestLog";
    [SerializeField] private string craftingMenuActionName = "ToggleCraftingMenu";
    [SerializeField] private string interactActionName = "Interact";
    [SerializeField] private string runActionName = "Run";
    [SerializeField] private string crouchActionName = "Crouch";
    [SerializeField] private string jumpActionName = "Jump";

    [Header("Sensitivity")]
    [SerializeField] private float mouseSensitivity = 1.0f;
    [SerializeField] private float gamepadSensitivity = 1.0f;

    #endregion

    #region Input Axis Names (Constants)

    // Using constants helps avoid typos and magic strings.
    private const string HorizontalAxis = "Horizontal";
    private const string VerticalAxis = "Vertical";
    private const string MouseXAxis = "Mouse X";
    private const string MouseYAxis = "Mouse Y";
    private const string GamepadLookXAxis = "Gamepad Look X"; // Assumes these are set up in Input Manager
    private const string GamepadLookYAxis = "Gamepad Look Y";

    #endregion

    private void Update()
    {
        HandleGlobalInput();
    }

    /// <summary>
    /// Checks for global inputs (like UI toggles) and invokes the relevant events.
    /// </summary>
    private void HandleGlobalInput()
    {
        // Using Input.GetButtonDown allows mapping to keys, buttons, etc. in the Input Manager.
        if (Input.GetButtonDown(pauseActionName)) OnPauseToggled?.Invoke();
        if (Input.GetButtonDown(mapActionName)) OnMapToggled?.Invoke();
        if (Input.GetButtonDown(inventoryActionName)) OnInventoryToggled?.Invoke();
        if (Input.GetButtonDown(characterSheetActionName)) OnCharacterSheetToggled?.Invoke();
        if (Input.GetButtonDown(questLogActionName)) OnQuestLogToggled?.Invoke();
        if (Input.GetButtonDown(craftingMenuActionName)) OnCraftingMenuToggled?.Invoke();
    }

    #region Public Input Getters

    public Vector2 GetMovementInput()
    {
        // GetAxis automatically handles keyboard and gamepad input if configured correctly.
        return new Vector2(Input.GetAxis(HorizontalAxis), Input.GetAxis(VerticalAxis));
    }

    public Vector2 GetLookInput()
    {
        // This combines mouse and gamepad look input, each with their own sensitivity.
        // Ensure 'Gamepad Look X' and 'Gamepad Look Y' axes are set up in the Input Manager.
        float lookX = (Input.GetAxis(MouseXAxis) * mouseSensitivity) + (Input.GetAxis(GamepadLookXAxis) * gamepadSensitivity);
        float lookY = (Input.GetAxis(MouseYAxis) * mouseSensitivity) + (Input.GetAxis(GamepadLookYAxis) * gamepadSensitivity);

        return new Vector2(lookX, lookY);
    }

    public bool GetJumpInput()
    {
        return Input.GetButtonDown(jumpActionName);
    }

    public bool GetInteractInput()
    {
        return Input.GetButtonDown(interactActionName);
    }

    public bool GetRunInput()
    {
        return Input.GetButton(runActionName);
    }

    public bool GetCrouchInput()
    {
        return Input.GetButton(crouchActionName);
    }

    #endregion
}