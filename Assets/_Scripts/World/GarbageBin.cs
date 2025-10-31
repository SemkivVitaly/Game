using UnityEngine;
using Unity.Netcode;

public class GarbageBin : NetworkBehaviour, IInteractable
{
    // NetworkVariable синхронизирует состояние между сервером и клиентами.
    // Только сервер может изменять это значение (NetworkVariableWritePermission.Server).
    private readonly NetworkVariable<bool> _hasBeenSearched = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public string GetInteractionPrompt()
    {
        // Клиенты читают синхронизированное значение для отображения правильной подсказки
        return _hasBeenSearched.Value ? "Мусорка пуста" : "Обыскать мусорку";
    }

    public void Interact(PlayerInteraction interactor)
    {
        // Клиент отправляет запрос на сервер для взаимодействия.
        // Мы не выполняем никакой логики на клиенте, кроме отправки RPC.
        InteractServerRpc();
    }

    [ServerRpc(RequireOwnership = false)]
    private void InteractServerRpc(ServerRpcParams rpcParams = default)
    {
        // Эта логика выполняется ИСКЛЮЧИТЕЛЬНО на сервере
        if (_hasBeenSearched.Value) return; // Проверка состояния на сервере

        // 1. Изменяем авторитетное состояние
        _hasBeenSearched.Value = true;

        // 2. Выполняем игровую логику (генерация предмета)
        var generatedItem = new ItemState 
        { 
            ItemID = Random.Range(0, 5), // ID какого-нибудь хлама 
            StackSize = 1, 
            Durability = Random.Range(10, 50)
        };
        
        // 3. Находим инвентарь игрока, который вызвал RPC, и добавляем ему предмет
        ulong senderClientId = rpcParams.Receive.SenderClientId;
        if (NetworkManager.Singleton.ConnectedClients.TryGetValue(senderClientId, out var client) && client.PlayerObject != null)
        {
            if(client.PlayerObject.TryGetComponent<PlayerInventory>(out var inventory))
            {
                inventory.AddItemServerRpc(generatedItem);
                Debug.Log($"Server: Gave item to client {senderClientId} from garbage bin.");
            }
        }

        // Никаких ClientRpc не нужно! Изменение NetworkVariable _hasBeenSearched автоматически
        // синхронизируется со всеми клиентами, и их GetInteractionPrompt() обновится сам.
    }
}