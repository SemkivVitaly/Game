using UnityEngine;
using Unity.Netcode;

// Базовый класс для всех интерактивных объектов в мире (двери, мусорки, NPC).
public abstract class Interactable : NetworkBehaviour
{
    // Этот метод должен вызываться только на сервере!
    public abstract void Interact(NetworkObject interactor);
}