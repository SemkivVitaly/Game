using Unity.Netcode;
using System;

namespace BumStorane.Items
{
    /// <summary>
    /// Структура для хранения уникального состояния экземпляра предмета.
    /// Эта структура будет синхронизироваться по сети.
    /// </summary>
    public struct ItemState : INetworkSerializable, IEquatable<ItemState>
    {
        // Уникальный ID для этого конкретного экземпляра предмета (полезно для отслеживания)
        public Guid InstanceId;
        // ID типа предмета из ItemDatabase
        public int ItemID;
        public int StackSize;
        
        // Состояния
        public float Durability;   // Прочность (0-100)
        public float Cleanliness;  // Чистота (0-100)
        public float Freshness;    // Свежесть (0-100) для еды

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            if (serializer.IsWriter)
            {
                byte[] guidBytes = InstanceId.ToByteArray();
                serializer.GetFastBufferWriter().WriteBytesSafe(guidBytes);
            }
            else
            {
                serializer.GetFastBufferReader().ReadBytesSafe(out byte[] guidBytes, 16);
                InstanceId = new Guid(guidBytes);
            }

            serializer.SerializeValue(ref ItemID);
            serializer.SerializeValue(ref StackSize);
            serializer.SerializeValue(ref Durability);
            serializer.SerializeValue(ref Cleanliness);
            serializer.SerializeValue(ref Freshness);
        }

        public bool Equals(ItemState other)
        {
            return InstanceId.Equals(other.InstanceId) &&
                   ItemID == other.ItemID &&
                   StackSize == other.StackSize &&
                   Durability.Equals(other.Durability) &&
                   Cleanliness.Equals(other.Cleanliness) &&
                   Freshness.Equals(other.Freshness);
        }
    }
}
