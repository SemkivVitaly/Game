using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

// Управляет вводом и движением персонажа, используя новый Input System.
// Force recompile to fix MissingMethodException
[RequireComponent(typeof(CharacterController))]
public class PlayerController : NetworkBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float groundCheckDistance = 0.1f; // Расстояние для проверки земли
    
    [Header("Crouch Settings")]
    [SerializeField] private float crouchHeight = 1f;
    [SerializeField] private float crouchSpeed = 5f;
    [SerializeField] private float crouchMoveSpeedMultiplier = 0.5f;
    
    [Header("Look Settings")]
    [SerializeField] private Transform playerCameraTransform;
    [SerializeField] private float mouseSensitivity = 100f;
    [SerializeField] private float xRotationClamp = 90f;

    [Header("Interaction Settings")]
    [SerializeField] private float interactDistance = 3f;
    
    [Header("Item Pickup Settings")]
    [SerializeField] private Transform handTransform;
    [SerializeField] private float pickupDistance = 3f;

    private CharacterController _controller;
    private PlayerInput _playerInput;
    
    private Vector2 _moveInput;
    private Vector2 _lookInput;
    private bool _jumpInput;
    private bool _crouchInput;
    private bool _isCrouching = false;
    
    private float _xRotation = 0f;
    private Vector3 _velocity;
    private float _originalHeight;
    private float _targetHeight;
    
    // Item pickup variables
    private GameObject _heldItem;
    private bool _isHoldingItem = false;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) 
        {
            enabled = false;
            // Отключаем PlayerInput для не-локальных игроков, чтобы они не считывали ввод
            var playerInput = GetComponent<PlayerInput>();
            if(playerInput != null)
            {
                playerInput.enabled = false;
            }

            // Отключаем камеру для не-локальных игроков
            if(playerCameraTransform != null && playerCameraTransform.gameObject.TryGetComponent<Camera>(out var cam))
            {
                cam.enabled = false;
            }
            if(playerCameraTransform != null && playerCameraTransform.gameObject.TryGetComponent<AudioListener>(out var listener))
            {
                listener.enabled = false;
            }
        }
    }

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _playerInput = GetComponent<PlayerInput>();
        _originalHeight = _controller.height;
        _targetHeight = _originalHeight;
    }

    private void Start()
    {
        if(IsOwner)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    // Methods called by PlayerInput component
    public void OnMove(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        _lookInput = context.ReadValue<Vector2>();
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        // Fire is handled as a button press, so we only care about performed
        // The actual fire logic would go here
        if (context.performed)
        {
            Debug.Log("Fire button pressed");
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!IsOwner || playerCameraTransform == null) return;

        if (context.performed)
        {
            if (_isHoldingItem)
            {
                DropItem();
            }
            else
            {
                PickupItem();
            }
        }
    }
    
    public void OnJump(InputAction.CallbackContext context)
    {
        if (!IsOwner) return;
        
        if (context.performed && IsGrounded())
        {
            _jumpInput = true;
        }
    }
    
    public void OnCrouch(InputAction.CallbackContext context)
    {
        if (!IsOwner) return;
        
        if (context.started)
        {
            _crouchInput = true;
            _isCrouching = true;
            _targetHeight = crouchHeight;
        }
        else if (context.canceled)
        {
            _crouchInput = false;
            _isCrouching = false;
            _targetHeight = _originalHeight;
        }
    }
    
    [ServerRpc]
    private void InteractServerRpc(ulong targetNetworkObjectId)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(targetNetworkObjectId, out var targetObject))
        {
            if (targetObject.TryGetComponent<Interactable>(out var interactable))
            {
                interactable.Interact(NetworkObject);
            }
        }
    }
    
    void Update()
    {
        if (!IsOwner) return;

        HandleLook();
        HandleMovement();
        HandleJump();
        HandleCrouch();
        ApplyGravity();
    }

    private bool IsGrounded()
    {
        // Use the CharacterController's built-in isGrounded property
        // But also add a manual check for more reliability
        if (_controller.isGrounded)
            return true;
            
        // Manual ground check using a raycast
        Vector3 rayStart = transform.position + Vector3.up * 0.1f;
        if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, groundCheckDistance + 0.1f))
        {
            return true;
        }
        
        return false;
    }

    private void HandleLook()
    {
        if (playerCameraTransform == null) return;
        
        float mouseX = _lookInput.x * mouseSensitivity * Time.deltaTime;
        float mouseY = _lookInput.y * mouseSensitivity * Time.deltaTime;

        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, -xRotationClamp, xRotationClamp);

        playerCameraTransform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    private void HandleMovement()
    {
        // Apply movement speed multiplier when crouching
        float currentMoveSpeed = _isCrouching ? moveSpeed * crouchMoveSpeedMultiplier : moveSpeed;
        
        Vector3 movement = new Vector3(_moveInput.x, 0, _moveInput.y);
        movement = transform.TransformDirection(movement);
        movement *= currentMoveSpeed * Time.deltaTime;
        
        _controller.Move(movement);
    }
    
    private void HandleJump()
    {
        if (_jumpInput && IsGrounded())
        {
            _velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
            _jumpInput = false;
        }
    }
    
    private void HandleCrouch()
    {
        // Smoothly adjust the character controller height
        _controller.height = Mathf.Lerp(_controller.height, _targetHeight, crouchSpeed * Time.deltaTime);
        // Adjust the center of the character controller to match the height change
        _controller.center = new Vector3(0, _controller.height / 2, 0);
    }
    
    private void ApplyGravity()
    {
        // Apply gravity
        if (IsGrounded() && _velocity.y < 0)
        {
            _velocity.y = -2f; // Small negative value to keep the character grounded
        }
        else
        {
            _velocity.y += gravity * Time.deltaTime;
        }
        
        _controller.Move(_velocity * Time.deltaTime);
    }
    
    private void PickupItem()
    {
        if (playerCameraTransform == null) return;
        
        if (Physics.Raycast(playerCameraTransform.position, playerCameraTransform.forward, out RaycastHit hit, pickupDistance))
        {
            // Check if the hit object is an item that can be picked up
            if (hit.collider.CompareTag("Item") || hit.collider.CompareTag("Pickup"))
            {
                _heldItem = hit.collider.gameObject;
                _isHoldingItem = true;
                
                // Disable the item's physics
                if (_heldItem.TryGetComponent<Rigidbody>(out Rigidbody rb))
                {
                    rb.isKinematic = true;
                }
                
                // Disable the item's collider
                if (_heldItem.TryGetComponent<Collider>(out Collider col))
                {
                    col.enabled = false;
                }
                
                // Parent the item to the hand
                if (handTransform != null)
                {
                    _heldItem.transform.SetParent(handTransform);
                    _heldItem.transform.localPosition = Vector3.zero;
                    _heldItem.transform.localRotation = Quaternion.identity;
                }
                else
                {
                    // If no hand transform is specified, parent to the camera
                    _heldItem.transform.SetParent(playerCameraTransform);
                    _heldItem.transform.localPosition = new Vector3(0.5f, -0.3f, 1f);
                    _heldItem.transform.localRotation = Quaternion.identity;
                }
            }
        }
    }
    
    private void DropItem()
    {
        if (!_isHoldingItem || _heldItem == null) return;
        
        // Unparent the item
        _heldItem.transform.SetParent(null);
        
        // Enable the item's physics
        if (_heldItem.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.isKinematic = false;
            // Add a small force to drop the item
            rb.AddForce(playerCameraTransform.forward * 2f, ForceMode.Impulse);
        }
        
        // Enable the item's collider
        if (_heldItem.TryGetComponent<Collider>(out Collider col))
        {
            col.enabled = true;
        }
        
        _heldItem = null;
        _isHoldingItem = false;
    }
}