using UnityEngine;
using System.Collections.Generic;

// Базовый класс для всех предметов в игре.
[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    public int id;
    public string itemName;
    public Sprite icon;
    public GameObject worldPrefab;
    public ItemRarity rarity;
    public bool isStackable = true;
}

// Пример наследования для одежды
[CreateAssetMenu(fileName = "New Clothing", menuName = "Inventory/Clothing")]
public class ClothingItemData : ItemData
{
    public ClothingSlot slot;
    // Бонусы к характеристикам
    public int healthBonus;
    public int coldResistance;
}

public enum ClothingSlot { Head, Body, Legs, Feet, RightHand, LeftHand, Backpack }