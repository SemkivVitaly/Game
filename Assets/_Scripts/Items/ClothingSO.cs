using UnityEngine;
using System.Collections.Generic;
using BumStorane.Player; // Необходимо для CharacterStat

namespace BumStorane.Items
{
    /// <summary>
    /// ScriptableObject для одежды. Наследуется от ItemSO.
    /// </summary>
    [CreateAssetMenu(fileName = "New Clothing", menuName = "BumStorane/Items/Clothing")]
    public class ClothingSO : ItemSO
    {
        [Header("Параметры Экипировки")]
        [Tooltip("Слот, в который экипируется этот предмет.")]
        public EquipmentSlot equipmentSlot;

        [Tooltip("Префаб модели, который будет отображаться на персонаже.")]
        public GameObject equippedPrefab;

        [Header("Характеристики")]
        [Tooltip("Максимальная прочность предмета.")]
        public float durabilityMax = 100f;
        
        [Tooltip("Максимальная чистота предмета.")]
        public float cleanlinessMax = 100f;
        
        [Tooltip("Модификаторы, которые этот предмет применяет к характеристикам персонажа.")]
        public List<StatModifier> statModifiers = new List<StatModifier>();
    }
}
