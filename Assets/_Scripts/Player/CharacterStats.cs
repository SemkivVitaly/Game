using Unity.Netcode;
using UnityEngine;
using BumStorane.Items;
using System.Collections.Generic;

namespace BumStorane.Player
{
    public class CharacterStats : NetworkBehaviour
    {
        // --- Потребности ---
        public NetworkVariable<float> Health = new(100f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<float> Hunger = new(100f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<float> Thirst = new(100f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<float> Energy = new(100f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<float> Hygiene = new(100f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<float> BladderNeed = new(0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server); // 0 = пустой, 100 = полный
        public NetworkVariable<float> BowelsNeed = new(0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server); // 0 = пустой, 100 = полный

        // --- Основные Характеристики ---
        public NetworkVariable<int> Strength = new(5, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);     // Сила
        public NetworkVariable<int> Agility = new(5, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);        // Ловкость
        public NetworkVariable<int> Luck = new(5, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);           // Удача
        public NetworkVariable<int> Eloquence = new(5, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);    // Красноречие

        // --- Вторичные/Расчетные Характеристики ---
        public NetworkVariable<float> ColdResistance = new(0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<float> HeatResistance = new(0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<float> Damage = new(0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<float> CritChance = new(0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        private PlayerEquipment _playerEquipment;
        public ItemDatabase itemDatabase; // Сделаем публичным для доступа из PlayerEquipment

        private void Awake()
        {
            _playerEquipment = GetComponent<PlayerEquipment>();
        }

        public override void OnNetworkSpawn()
        {
            if (IsServer)
            {
                // На сервере подписываемся на изменение экипировки, чтобы пересчитать статы
                _playerEquipment.OnEquipmentChanged += (_, __) => RecalculateStats();
            }
        }

        /// <summary>
        /// Пересчитывает вторичные характеристики на основе базовых и экипировки.
        /// Должен вызываться только на сервере.
        /// </summary>
        public void RecalculateStats()
        {
            if (!IsServer) return;

            if (itemDatabase == null) 
            {
                itemDatabase = FindObjectOfType<ItemDatabase>();
                if (itemDatabase == null) 
                {
                    Debug.LogError("ItemDatabase not found for CharacterStats recalculation!");
                    return;
                }
            }

            // --- Сброс до базовых значений ---
            int strength = 5;
            int agility = 5;
            int luck = 5;
            int eloquence = 5;
            float coldRes = 0f;
            float heatRes = 0f;
            float damageBonus = 0f;
            float critBonus = 0f;

            IReadOnlyList<ItemState> equippedItems = _playerEquipment.EquippedItems;
            
            foreach (var itemState in equippedItems)
            {
                if (itemState.ItemID != -1)
                {
                    if (itemDatabase.TryGetItem(itemState.ItemID, out ItemSO itemSO) && itemSO is ClothingSO clothingSO)
                    {
                        foreach (var modifier in clothingSO.statModifiers)
                        {
                            switch (modifier.stat)
                            {
                                // Базовые характеристики
                                case CharacterStat.Strength: strength += (int)modifier.value; break;
                                case CharacterStat.Agility: agility += (int)modifier.value; break;
                                case CharacterStat.Luck: luck += (int)modifier.value; break;
                                case CharacterStat.Eloquence: eloquence += (int)modifier.value; break;
                                // Вторичные характеристики
                                case CharacterStat.ColdResistance: coldRes += modifier.value; break;
                                case CharacterStat.HeatResistance: heatRes += modifier.value; break;
                                case CharacterStat.Damage: damageBonus += modifier.value; break;
                                case CharacterStat.CritChance: critBonus += modifier.value; break;
                            }
                        }
                    }
                }
            }

            // Применяем базовые характеристики
            Strength.Value = strength;
            Agility.Value = agility;
            Luck.Value = luck;
            Eloquence.Value = eloquence;

            // Рассчитываем и применяем вторичные характеристики
            ColdResistance.Value = coldRes;
            HeatResistance.Value = heatRes;
            Damage.Value = Strength.Value + damageBonus; // Урон = Сила + бонус от экипировки
            CritChance.Value = Luck.Value * 0.5f + critBonus; // Крит = Удача * 0.5 + бонус
        }
    }

    public enum CharacterStat
    {
        Health, Hunger, Thirst, Energy, Hygiene, BladderNeed, BowelsNeed, // Потребности
        Strength, Agility, Luck, Eloquence, // Базовые
        ColdResistance, HeatResistance, Damage, CritChance // Вторичные
    }

    [System.Serializable]
    public struct StatModifier
    {
        public CharacterStat stat;
        public float value;
    }
}
