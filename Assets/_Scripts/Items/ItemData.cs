using UnityEngine;
using BumStorane.Items;

/// <summary>
/// Defines the functional category of an item.
/// </summary>
public enum ItemType { Apparel, Tool, Food, Resource, Junk }

/// <summary>
/// A ScriptableObject that holds the definition and constant data for a game item.
/// </summary>
[CreateAssetMenu(fileName = "NewItemData", menuName = "Game/Items/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Core Information")]
    [Tooltip("The unique identifier for this item. Should be set by the ItemDatabase.")]
    [field: SerializeField]
    public int ID { get; internal set; }

    [Tooltip("The display name of the item.")]
    [field: SerializeField]
    public string ItemName { get; private set; }

    [Tooltip("The detailed description of the item, shown in the UI.")]
    [TextArea(3, 5)]
    [field: SerializeField]
    public string Description { get; private set; }

    [Tooltip("The icon representing the item in the UI.")]
    [field: SerializeField]
    public Sprite Icon { get; private set; }

    [Tooltip("The category this item belongs to.")]
    [field: SerializeField]
    public ItemType Type { get; private set; }

    [Tooltip("The rarity level of this item, often used for color-coding and value.")]
    [field: SerializeField]
    public ItemRarity Rarity { get; private set; }

    [Header("World Representation")]
    [Tooltip("The prefab to instantiate when this item is dropped into the game world.")]
    [field: SerializeField]
    public GameObject WorldPrefab { get; private set; }
}
