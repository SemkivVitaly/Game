using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

// Управляет мини-картой
public class MiniMap : MonoBehaviour
{
    [Header("Map Settings")]
    [SerializeField] private RawImage mapImage;
    [SerializeField] private RectTransform playerIcon;
    [SerializeField] private RectTransform npcContainer;
    [SerializeField] private GameObject npcMarkerPrefab;
    
    [Header("Map Bounds")]
    [SerializeField] private Vector2 mapWorldSize = new Vector2(100, 100);
    [SerializeField] private Vector2 mapImageSize = new Vector2(200, 200);
    
    [Header("References")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private List<Transform> npcTransforms = new List<Transform>();
    
    private Dictionary<Transform, RectTransform> npcMarkers = new Dictionary<Transform, RectTransform>();
    
    private void Start()
    {
        // Инициализация мини-карты
        InitializeMap();
    }
    
    private void InitializeMap()
    {
        // В реальной реализации здесь будет загрузка текстуры карты
        if (mapImage != null)
        {
            // mapImage.texture = LoadMapTexture();
        }
    }
    
    private void Update()
    {
        UpdatePlayerPosition();
        UpdateNPCPositions();
    }
    
    private void UpdatePlayerPosition()
    {
        if (playerTransform == null || playerIcon == null) return;
        
        // Конвертируем мировую позицию игрока в координаты мини-карты
        Vector2 mapPosition = WorldToMapPosition(playerTransform.position);
        playerIcon.anchoredPosition = mapPosition;
        
        // Поворачиваем иконку игрока в направлении движения
        playerIcon.rotation = Quaternion.Euler(0, 0, -playerTransform.eulerAngles.y);
    }
    
    private void UpdateNPCPositions()
    {
        if (npcContainer == null) return;
        
        foreach (var npcTransform in npcTransforms)
        {
            if (npcTransform == null) continue;
            
            // Создаем маркер, если его еще нет
            if (!npcMarkers.ContainsKey(npcTransform))
            {
                CreateNPCMarker(npcTransform);
            }
            
            // Обновляем позицию маркера
            RectTransform marker = npcMarkers[npcTransform];
            Vector2 mapPosition = WorldToMapPosition(npcTransform.position);
            marker.anchoredPosition = mapPosition;
        }
    }
    
    private void CreateNPCMarker(Transform npcTransform)
    {
        if (npcMarkerPrefab == null || npcContainer == null) return;
        
        GameObject markerObject = Instantiate(npcMarkerPrefab, npcContainer);
        RectTransform marker = markerObject.GetComponent<RectTransform>();
        
        if (marker != null)
        {
            npcMarkers[npcTransform] = marker;
        }
    }
    
    private Vector2 WorldToMapPosition(Vector3 worldPosition)
    {
        // Конвертируем мировые координаты в координаты мини-карты
        // Предполагаем, что центр карты находится в точке (0, 0)
        
        float x = (worldPosition.x / mapWorldSize.x) * mapImageSize.x;
        float z = (worldPosition.z / mapWorldSize.y) * mapImageSize.y;
        
        return new Vector2(x, z);
    }
    
    // Методы для управления мини-картой
    public void SetPlayerTransform(Transform player)
    {
        playerTransform = player;
    }
    
    public void AddNPCTransform(Transform npc)
    {
        if (!npcTransforms.Contains(npc))
        {
            npcTransforms.Add(npc);
        }
    }
    
    public void RemoveNPCTransform(Transform npc)
    {
        npcTransforms.Remove(npc);
        
        // Удаляем маркер NPC
        if (npcMarkers.ContainsKey(npc))
        {
            Destroy(npcMarkers[npc].gameObject);
            npcMarkers.Remove(npc);
        }
    }
    
    public void SetMapTexture(Texture2D texture)
    {
        if (mapImage != null)
        {
            mapImage.texture = texture;
        }
    }
    
    public void ToggleMap()
    {
        gameObject.SetActive(!gameObject.activeSelf);
    }
    
    public void ZoomIn()
    {
        // Увеличиваем масштаб карты
        mapWorldSize *= 0.8f;
    }
    
    public void ZoomOut()
    {
        // Уменьшаем масштаб карты
        mapWorldSize *= 1.2f;
    }
}