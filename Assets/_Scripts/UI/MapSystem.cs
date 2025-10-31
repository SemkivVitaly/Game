using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using TMPro; // Added for TextMeshPro

[System.Serializable]
public class MapLocation
{
    public string locationName;
    public Vector3 worldPosition;
    public Sprite locationIcon;
    public bool isDiscovered = false;
    [TextArea(3, 5)]
    public string description = "";
}

public class MapSystem : MonoBehaviour
{
    // A more robust and performant singleton pattern.
    // The instance is set in Awake and is private set.
    public static MapSystem Instance { get; private set; }

    [Header("Map Settings")]
    [Tooltip("A list of all discoverable locations on the map.")]
    [SerializeField] private List<MapLocation> locations = new List<MapLocation>();
    [Tooltip("Scales world coordinates to map coordinates. E.g., a value of 10 means 10 world units = 1 map UI unit.")]
    [SerializeField] private float worldToMapScale = 10f;

    [Header("UI Elements")]
    [SerializeField] private GameObject mapPanel;
    [SerializeField] private RectTransform locationMarkersContainer;
    [SerializeField] private GameObject locationMarkerPrefab;
    [SerializeField] private RectTransform playerMarker;
    [SerializeField] private Button closeButton;

    [Header("Player Reference")]
    [SerializeField] private Transform playerTransform;

    // Dictionaries provide fast O(1) lookups, which is much more performant than List.Find().
    private readonly Dictionary<string, MapLocation> _locationData = new Dictionary<string, MapLocation>();
    private readonly Dictionary<string, GameObject> _locationMarkers = new Dictionary<string, GameObject>();

    private void Awake()
    {
        // Singleton setup
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        Initialize();
    }

    private void Initialize()
    {
        // Validate critical dependencies to fail fast during development if something is not set up correctly.
        if (mapPanel == null || locationMarkersContainer == null || locationMarkerPrefab == null || playerMarker == null || playerTransform == null)
        {
            Debug.LogError("MapSystem is missing critical references. Please assign them in the Inspector.");
            enabled = false; // Disable the component
            return;
        }

        // Populate the dictionary for fast lookups.
        foreach (var location in locations)
        {
            if (!_locationData.ContainsKey(location.locationName))
            {
                _locationData.Add(location.locationName, location);
            }
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(HideMap);
        }

        InitializeMapMarkers();
        mapPanel.SetActive(false);
    }

    private void InitializeMapMarkers()
    {
        foreach (var location in _locationData.Values)
        {
            GameObject markerObject = Instantiate(locationMarkerPrefab, locationMarkersContainer);
            LocationMarker marker = markerObject.GetComponent<LocationMarker>();

            if (marker != null)
            {
                marker.Setup(location);
                // Convert world position to a fixed 2D map position once.
                Vector2 mapPosition = new Vector2(location.worldPosition.x, location.worldPosition.z) / worldToMapScale;
                markerObject.GetComponent<RectTransform>().anchoredPosition = mapPosition;

                _locationMarkers[location.locationName] = markerObject;
                // Only show markers that are already discovered.
                markerObject.SetActive(location.isDiscovered);
            }
            else
            {
                Debug.LogWarning($"LocationMarkerPrefab is missing the LocationMarker component.");
                Destroy(markerObject);
            }
        }
    }

    private void Update()
    {
        // Only update the player's marker position when the map is active.
        // This is much more efficient than updating all markers every frame.
        if (mapPanel.activeSelf)
        {
            UpdatePlayerMarkerPosition();
        }
    }

    private void UpdatePlayerMarkerPosition()
    {
        Vector2 playerMapPosition = new Vector2(playerTransform.position.x, playerTransform.position.z) / worldToMapScale;
        playerMarker.anchoredPosition = playerMapPosition;
    }

    public void ShowMap()
    {
        mapPanel.SetActive(true);
        UpdatePlayerMarkerPosition(); // Update immediately on show
    }

    public void HideMap()
    {
        mapPanel.SetActive(false);
    }

    public void ToggleMap()
    {
        bool isActive = !mapPanel.activeSelf;
        mapPanel.SetActive(isActive);
        if (isActive)
        {
            UpdatePlayerMarkerPosition();
        }
    }

    public void DiscoverLocation(string locationName)
    {
        if (_locationData.TryGetValue(locationName, out MapLocation location) && !location.isDiscovered)
        {
            location.isDiscovered = true;

            // Activate the corresponding marker.
            if (_locationMarkers.TryGetValue(locationName, out GameObject markerObject))
            {
                markerObject.SetActive(true);
            }

            Debug.Log($"Discovered location: {locationName}");

            // Example of showing a notification.
            NotificationSystem.Instance?.ShowNotification("New Location!", $"You discovered {locationName}", NotificationSystem.NotificationType.Info, 3f);
        }
    }

    public float GetDistanceToLocation(string locationName)
    {
        if (_locationData.TryGetValue(locationName, out MapLocation location))
        {
            return Vector3.Distance(playerTransform.position, location.worldPosition);
        }
        return -1f;
    }

    private void OnDestroy()
    {
        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(HideMap);
        }
    }
}

// It's recommended to place this in its own file: LocationMarker.cs
public class LocationMarker : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText; // Using TextMeshPro
    [SerializeField] private Button markerButton;

    private MapLocation _location;

    private void Start()
    {
        if (markerButton != null)
        {
            markerButton.onClick.AddListener(OnMarkerClicked);
        }
    }

    private void OnDestroy()
    {
        if (markerButton != null)
        {
            markerButton.onClick.RemoveListener(OnMarkerClicked);
        }
    }

    public void Setup(MapLocation location)
    {
        this._location = location;

        if (iconImage != null)
        {
            iconImage.sprite = location.locationIcon;
            iconImage.enabled = location.locationIcon != null;
        }

        if (nameText != null)
        {
            nameText.text = location.locationName;
        }
    }

    private void OnMarkerClicked()
    {
        if (_location != null)
        {
            Debug.Log($"Clicked on {_location.locationName}: {_location.description}");
            // Example of showing a notification.
            NotificationSystem.Instance?.ShowNotification(_location.locationName, _location.description, NotificationSystem.NotificationType.Info, 4f);
        }
    }
}