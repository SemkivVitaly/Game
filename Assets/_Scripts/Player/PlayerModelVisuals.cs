using UnityEngine;
using BumStorane.Items;
using System.Collections.Generic;

namespace BumStorane.Player
{
    /// <summary>
    /// Управляет визуальным отображением экипированных предметов на 3D модели.
    /// </summary>
    public class PlayerModelVisuals : MonoBehaviour
    {
        // Словарь для хранения ссылок на созданные объекты экипировки
        private readonly Dictionary<EquipmentSlot, GameObject> m_EquippedVisuals = new Dictionary<EquipmentSlot, GameObject>();
        
        [Header("Точки крепления для экипировки")]
        [SerializeField] private Transform m_HeadAttachment;
        [SerializeField] private Transform m_TorsoAttachment;
        [SerializeField] private Transform m_PantsAttachment;
        [SerializeField] private Transform m_RightFootAttachment;
        [SerializeField] private Transform m_LeftFootAttachment;
        [SerializeField] private Transform m_BackpackAttachment;
        [SerializeField] private Transform m_RightHandAttachment;
        [SerializeField] private Transform m_LeftHandAttachment;

        /// <summary>
        /// Обновляет визуальное представление предмета в указанном слоте.
        /// Вызывается при изменении NetworkVariable в PlayerEquipment.
        /// </summary>
        public void UpdateEquipmentVisuals(EquipmentSlot slot, ItemState newItem)
        {
            // Удаляем старый объект, если он был
            if (m_EquippedVisuals.TryGetValue(slot, out GameObject oldVisual))
            {
                if (oldVisual != null)
                {
                    Destroy(oldVisual);
                }
                m_EquippedVisuals.Remove(slot);
            }

            // Если новый предмет не пустой, создаем его модель
            if (newItem.ItemID != -1)
            {
                if (GameManager.Instance != null && GameManager.Instance.itemDatabase != null)
                {
                    ItemSO itemSO = GameManager.Instance.itemDatabase.GetItem(newItem.ItemID);
                    
                    if (itemSO is ClothingSO clothingSO && clothingSO.equippedPrefab != null)
                    {
                        Transform parent = GetAttachmentPoint(slot);
                        if (parent != null)
                        {
                            GameObject newVisual = Instantiate(clothingSO.equippedPrefab, parent);
                            newVisual.transform.localPosition = Vector3.zero;
                            newVisual.transform.localRotation = Quaternion.identity;
                            m_EquippedVisuals[slot] = newVisual;
                        }
                    }
                }
            }
        }
        
        private Transform GetAttachmentPoint(EquipmentSlot slot)
        {
            switch (slot)
            {
                case EquipmentSlot.Head: return m_HeadAttachment;
                case EquipmentSlot.Jacket: return m_TorsoAttachment;
                case EquipmentSlot.Shirt: return m_TorsoAttachment;
                case EquipmentSlot.Pants: return m_PantsAttachment;
                case EquipmentSlot.RightFoot: return m_RightFootAttachment;
                case EquipmentSlot.LeftFoot: return m_LeftFootAttachment;
                case EquipmentSlot.Backpack: return m_BackpackAttachment;
                case EquipmentSlot.RightHand: return m_RightHandAttachment;
                case EquipmentSlot.LeftHand: return m_LeftHandAttachment;
                default: return null;
            }
        }
    }
}
