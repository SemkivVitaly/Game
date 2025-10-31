using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

// Helper class to manage a Point of Interest icon on the minimap
public class MinimapPOIIcon 
{
    public RectTransform Icon { get; }
    public Transform WorldTransform { get; private set; }
    public bool IsStatic { get; } // Is the POI fixed or following a moving transform?
    private Vector3 _staticPosition; // Constructor for moving POIs
    
    public MinimapPOIIcon(RectTransform icon, Transform worldTransform) 
    {
        Icon = icon;
        WorldTransform = worldTransform;
        IsStatic = false;
        Icon.gameObject.SetActive(true);
    }
    
    // Constructor for static POIs
    public MinimapPOIIcon(RectTransform icon, Vector3 worldPosition) 
    {
        Icon = icon;
        _staticPosition = worldPosition;
        IsStatic = true;
        WorldTransform = null; // Ensure no dangling reference
        Icon.gameObject.SetActive(true);
    }
    
    public Vector3 GetWorldPosition() 
    {
        return IsStatic ? _staticPosition : WorldTransform.position;
    }
    
    public void Deactivate() 
    {
        Icon.gameObject.SetActive(false);
    }
}

[DisallowMultipleComponent]
public class MinimapUI : MonoBehaviour 
{
    [Header("UI Components")]
    [Tooltip("The camera used for rendering the minimap.")]
    [SerializeField] private Camera minimapCamera;
    [Tooltip("The UI element that represents the player on the minimap.")]
    [SerializeField] private RectTransform playerIcon;
    [Tooltip("The prefab for a Point of Interest icon.")]
    [SerializeField] private RectTransform poiIconPrefab;
    [Tooltip("The parent transform for instantiated POI icons.")]
    [SerializeField] private RectTransform poiContainer;
    
    [Header("Settings")]
    [Tooltip("The scale of the world map relative to the minimap UI. Higher value = more zoomed in.")]
    [SerializeField] private float mapScale = 2.0f;
    [Tooltip("Should the player icon and POIs rotate with the player?")]
    [SerializeField] private bool rotateWithPlayer = true;
    
    // --- Private Fields ---
    private Transform _playerTransform;
    private Transform _minimapCameraTransform;
    private readonly List<MinimapPOIIcon> _activePOIs = new List<MinimapPOIIcon>();
    private readonly Queue<RectTransform> _poiPool = new Queue<RectTransform>();
    private const float CameraPitchAngle = 90.0f;
    private bool _isInitialized = false;
    
    private void Awake() 
    {
        // Cache the camera's transform for performance.
        if (minimapCamera != null) 
        {
            _minimapCameraTransform = minimapCamera.transform;
        }
        else 
        {
            Debug.LogError("Minimap Camera is not assigned!", this);
            enabled = false; // Disable the component if a critical reference is missing.
            return;
        }
        
        if (playerIcon == null) 
        {
            Debug.LogWarning("Player Icon is not assigned. The player will not be visible on the minimap.", this);
        }
    }
    
    /// <summary>
    /// Initializes the minimap with the player's transform.
    /// This should be called by a game manager or the player itself.
    /// </summary>
    /// <param name="playerTransformToFollow">The transform of the player.</param>
    public void Initialize(Transform playerTransformToFollow) 
    {
        _playerTransform = playerTransformToFollow;
        if (_playerTransform == null) 
        {
            Debug.LogError("Provided player transform is null. Minimap cannot be initialized.", this);
            enabled = false;
            return;
        }
        _isInitialized = true;
    }
    
    private void LateUpdate() 
    {
        // Guard clause: Do nothing if not initialized.
        if (!_isInitialized) return;
        UpdateCameraPosition();
        UpdatePlayerIcon();
        UpdateAllPOIs();
    }
    
    private void UpdateCameraPosition() 
    {
        Vector3 newPosition = _playerTransform.position;
        newPosition.y = _minimapCameraTransform.position.y;
        _minimapCameraTransform.position = newPosition;
        
        if (!rotateWithPlayer) 
        {
            // Reset rotation if not rotating with player
            _minimapCameraTransform.rotation = Quaternion.Euler(CameraPitchAngle, 0f, 0f);
        }
    }
    
    private void UpdatePlayerIcon() 
    {
        if (playerIcon == null) return;
        
        // If the map rotates, the player icon should rotate in the opposite direction
        // to always point "up" relative to the UI.
        if (rotateWithPlayer) 
        {
            float playerYRotation = _playerTransform.eulerAngles.y;
            playerIcon.localRotation = Quaternion.Euler(0f, 0f, playerYRotation);
            // The camera itself does not rotate in this mode; instead, the map content (POIs) rotate around the player.
            _minimapCameraTransform.rotation = Quaternion.Euler(CameraPitchAngle, 0f, 0f);
        }
        else 
        {
            // If map doesn't rotate, the player icon points towards the player's forward direction.
            _minimapCameraTransform.rotation = Quaternion.Euler(CameraPitchAngle, _playerTransform.eulerAngles.y, 0f);
            playerIcon.localRotation = Quaternion.identity; // Icon faces up on the map.
        }
    }
    
    private void UpdateAllPOIs() 
    {
        for (int i = 0; i < _activePOIs.Count; i++) 
        {
            UpdatePOIPosition(_activePOIs[i]);
        }
    }
    
    private void UpdatePOIPosition(MinimapPOIIcon poi) 
    {
        Vector3 offset = poi.GetWorldPosition() - _playerTransform.position;
        Vector2 minimapPosition = new Vector2(offset.x, offset.z) * mapScale;
        
        if (rotateWithPlayer) 
        {
            // Rotate the POI position around the center (player) based on player's rotation
            float playerYRad = -_playerTransform.eulerAngles.y * Mathf.Deg2Rad;
            float cosY = Mathf.Cos(playerYRad);
            float sinY = Mathf.Sin(playerYRad);
            float newX = minimapPosition.x * cosY - minimapPosition.y * sinY;
            float newY = minimapPosition.x * sinY + minimapPosition.y * cosY;
            minimapPosition = new Vector2(newX, newY);
        }
        
        poi.Icon.anchoredPosition = minimapPosition;
    }
    
    /// <summary>
    /// Adds a Point of Interest that follows a transform.
    /// </summary>
    /// <param name="worldTransform">The world transform to track.</param>
    /// <returns>The created POI icon, which can be used to remove it later.</returns>
    public MinimapPOIIcon AddPOI(Transform worldTransform) 
    {
        if (worldTransform == null) return null;
        RectTransform newIcon = GetFromPool();
        var poi = new MinimapPOIIcon(newIcon, worldTransform);
        _activePOIs.Add(poi);
        return poi;
    }
    
    /// <summary>
    /// Adds a static Point of Interest at a fixed world position.
    /// </summary>
    /// <param name="worldPosition">The static world position to mark.</param>
    /// <returns>The created POI icon, which can be used to remove it later.</returns>
    public MinimapPOIIcon AddPOI(Vector3 worldPosition) 
    {
        RectTransform newIcon = GetFromPool();
        var poi = new MinimapPOIIcon(newIcon, worldPosition);
        _activePOIs.Add(poi);
        return poi;
    }
    
    /// <summary>
    /// Removes a Point of Interest from the minimap.
    /// </summary>
    /// <param name="poiToRemove">The POI icon object to remove.</param>
    public void RemovePOI(MinimapPOIIcon poiToRemove) 
    {
        if (poiToRemove != null && _activePOIs.Remove(poiToRemove)) 
        {
            ReturnToPool(poiToRemove.Icon);
            poiToRemove.Deactivate();
        }
    }
    
    // --- Object Pooling ---
    private RectTransform GetFromPool() 
    {
        if (_poiPool.Count > 0) 
        {
            RectTransform icon = _poiPool.Dequeue();
            icon.gameObject.SetActive(true);
            return icon;
        }
        
        if (poiIconPrefab != null && poiContainer != null) 
        {
            RectTransform newIcon = Instantiate(poiIconPrefab, poiContainer);
            return newIcon;
        }
        
        Debug.LogError("Cannot create POI icon: prefab or container is missing.", this);
        return null;
    }
    
    private void ReturnToPool(RectTransform icon) 
    {
        if (icon != null && poiContainer != null) 
        {
            icon.SetParent(poiContainer, false);
            icon.anchoredPosition = Vector2.zero;
            icon.localRotation = Quaternion.identity;
            icon.localScale = Vector3.one;
            _poiPool.Enqueue(icon);
        }
    }
    
    private void OnDestroy() 
    {
        // Clean up all active POIs
        foreach (var poi in _activePOIs) 
        {
            if (poi.Icon != null) 
            {
                Destroy(poi.Icon.gameObject);
            }
        }
        
        // Clean up pooled POIs
        while (_poiPool.Count > 0) 
        {
            RectTransform icon = _poiPool.Dequeue();
            if (icon != null) 
            {
                Destroy(icon.gameObject);
            }
        }
    }
}