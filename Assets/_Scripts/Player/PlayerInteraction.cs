using UnityEngine;
using UnityEngine.Assertions;
using Unity.Netcode;
using UnityEngine.InputSystem;
using System;

/// <summary>
/// Handles player interaction with IInteractable objects in the world.
/// This component is client-authoritative for detection and server-authoritative for execution.
/// It uses the new Input System and is decoupled from the UI via events.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerInput))] // Ensures the PlayerInput component is present.
public class PlayerInteraction : NetworkBehaviour
{
    [Header("Configuration")]
    [Tooltip("The camera used for raycasting. Determines the interaction origin and direction.")]
    [SerializeField] private Camera playerCamera;
    [Tooltip("The maximum distance from the camera at which interactions are possible.")]
    [SerializeField] private float interactionDistance = 3.0f;
    [Tooltip("The layers that this script will check for interactable objects.")]
    [SerializeField] private LayerMask interactableLayer;

    // Events for decoupling from other systems like UI.
    public event Action<string> OnInteractableFocused;
    public event Action OnInteractableCleared;

    // Cached components for performance.
    private Transform _cameraTransform;
    private PlayerInput _playerInput;
    private InputAction _interactAction;

    // Current state.
    private IInteractable _focusedInteractable;
    private NetworkObject _focusedNetworkObject;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        // Assumes an "Interact" action is defined in the PlayerInput's Action Map.
        _interactAction = _playerInput.actions["Interact"];
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            enabled = false;
            return;
        }

        Assert.IsNotNull(playerCamera, $"{nameof(playerCamera)} is not assigned on {gameObject.name}. Please assign it in the Inspector.");
        _cameraTransform = playerCamera.transform;

        // Subscribe to the input action event.
        _interactAction.performed += HandleInteractionInput;
    }

    public override void OnNetworkDespawn()
    {
        if (IsOwner)
        {
            // Unsubscribe to prevent memory leaks.
            _interactAction.performed -= HandleInteractionInput;
        }
    }

    private void Update()
    {
        // Detection logic runs every frame for responsiveness.
        HandleInteractionDetection();
    }

    /// <summary>
    /// Performs a raycast to detect interactable objects and updates the focused state.
    /// </summary>
    private void HandleInteractionDetection()
    {
        // Raycast from the cached camera transform.
        if (Physics.Raycast(_cameraTransform.position, _cameraTransform.forward, out RaycastHit hit, interactionDistance, interactableLayer))
        {
            // Use GetComponentInParent for flexibility, allowing colliders on child objects.
            var interactable = hit.collider.GetComponentInParent<IInteractable>();
            var networkObject = hit.collider.GetComponentInParent<NetworkObject>();

            if (interactable != null && networkObject != null)
            {
                // A valid interactable was found.
                if (interactable != _focusedInteractable)
                {
                    SetFocusedInteractable(interactable, networkObject);
                }
                return; // Exit early as we've found a valid target.
            }
        }

        // If we reach here, the raycast hit nothing or an invalid object.
        ClearFocusedInteractable();
    }

    /// <summary>
    /// Callback for the Interact input action.
    /// </summary>
    private void HandleInteractionInput(InputAction.CallbackContext context)
    {
        if (_focusedInteractable != null && _focusedNetworkObject != null)
        {
            InteractWithObjectServerRpc(_focusedNetworkObject);
        }
    }

    private void SetFocusedInteractable(IInteractable newInteractable, NetworkObject newNetworkObject)
    {
        _focusedInteractable = newInteractable;
        _focusedNetworkObject = newNetworkObject;
        OnInteractableFocused?.Invoke(_focusedInteractable.GetInteractionPrompt());
    }

    private void ClearFocusedInteractable()
    {
        if (_focusedInteractable != null)
        {
            _focusedInteractable = null;
            _focusedNetworkObject = null;
            OnInteractableCleared?.Invoke();
        }
    }

    [ServerRpc]
    private void InteractWithObjectServerRpc(NetworkObjectReference targetObjectRef)
    {
        if (!targetObjectRef.TryGet(out NetworkObject targetObject)) return;

        // Server-side validation: Use squared magnitude for a more performant distance check.
        float interactionDistBuffered = interactionDistance * 1.1f; // 10% buffer for latency.
        float maxDistSqr = interactionDistBuffered * interactionDistBuffered;

        if ((targetObject.transform.position - transform.position).sqrMagnitude > maxDistSqr)
        {
            // Player is too far away. Reject interaction.
            return;
        }

        if (targetObject.TryGetComponent<IInteractable>(out var interactable))
        {
            interactable.Interact(this);
        }
    }
}

/// <summary>
/// Interface for all objects that the player can interact with.
/// </summary>
public interface IInteractable
{
    string GetInteractionPrompt();
    void Interact(PlayerInteraction playerInteraction);
}