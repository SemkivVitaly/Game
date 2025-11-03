using UnityEngine;

// Тип предмета
public enum ItemType
{
    Food,
    Clothing,
    Tool,
    Ingredient,
    Junk,
    Money
}

// Редкость предмета
public enum ItemRarity
{
    Common,       // Обычная
    Rare,         // Редкая
    Legendary     // Легендарная
}

// Состояние свежести продуктов
public enum Freshness
{
    Fresh,        // Свежий
    Aged,         // Полежавший
    Spoiled       // Не свежий
}