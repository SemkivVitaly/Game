using UnityEngine;

namespace BumStorane.Items
{
    /// <summary>
    /// Абстрактный базовый ScriptableObject для всех предметов в игре.
    /// Содержит статичные данные, которые не меняются для всех экземпляров одного и того же предмета.
    /// </summary>
    public abstract class ItemSO : ScriptableObject
    {
        [Header("Основная информация")]
        [Tooltip("Уникальный идентификатор предмета. Назначается через ItemDatabaseEditor.")]
        [field: SerializeField]
        public int ID { get; internal set; } = -1;

        [Tooltip("Название предмета, отображаемое в UI.")]
        public string itemName;

        [Tooltip("Описание предмета, отображаемое в UI.")]
        [TextArea(3, 5)]
        public string description;

        [Tooltip("Иконка предмета для инвентаря.")]
        public Sprite icon;

        [Tooltip("Редкость предмета.")]
        public ItemRarity rarity;

        [Tooltip("Максимальное количество предметов в одном слоте инвентаря.")]
        [Range(1, 999)]
        public int maxStackSize = 1;
        
        [Tooltip("Базовая стоимость предмета при продаже.")]
        public int baseValue;

        [Tooltip("Префаб для отображения предмета в игровом мире (когда он выброшен).")]
        public GameObject worldPrefab;
    }
}