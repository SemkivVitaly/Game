using Unity.Netcode;
using UnityEngine;
using System;
using BumStorane.Player;

public enum PlayerMode
{
    Normal, // Для взаимодействия с миром, попрошайничества
    Combat, // Для драк, использования оружия
    Cooking // Для использования кухонных инструментов
}

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(CharacterStats))]
[RequireComponent(typeof(PlayerInventory))]
[RequireComponent(typeof(PlayerEquipment))]
[RequireComponent(typeof(PlayerSkills))]
[RequireComponent(typeof(PlayerInteraction))]
public class PlayerController : NetworkBehaviour
{
    public event Action<PlayerMode, PlayerMode> OnModeChanged;

    private readonly NetworkVariable<PlayerMode> _currentMode = new(PlayerMode.Normal, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public PlayerMode CurrentMode => _currentMode.Value;

    private CharacterController _characterController;
    private CharacterStats _characterStats;
    private PlayerInventory _playerInventory;
    private PlayerEquipment _playerEquipment;
    private PlayerSkills _playerSkills;
    private PlayerInteraction _playerInteraction;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _characterStats = GetComponent<CharacterStats>();
        _playerInventory = GetComponent<PlayerInventory>();
        _playerEquipment = GetComponent<PlayerEquipment>();
        _playerSkills = GetComponent<PlayerSkills>();
        _playerInteraction = GetComponent<PlayerInteraction>();
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        _currentMode.OnValueChanged += HandleModeChanged;

        if (IsOwner)
        {
            OnModeChanged?.Invoke(CurrentMode, CurrentMode);
        }
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        _currentMode.OnValueChanged -= HandleModeChanged;
    }

    private void Update()
    {
        if (!IsOwner) return;

        HandlePlayerInput();
    }

    private void HandlePlayerInput()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            RequestNextModeServerRpc();
        }

        if (Input.GetButtonDown("Fire1")) // ЛКМ
        {
            PerformAction();
        }
    }

    private void HandleModeChanged(PlayerMode previousMode, PlayerMode newMode)
    {
        OnModeChanged?.Invoke(previousMode, newMode);
        if(IsOwner)
        {
            // Здесь можно обновлять UI, который показывает текущий режим
            Debug.Log($"Player mode switched to: {newMode}");
        }
    }

    [ServerRpc]
    private void RequestNextModeServerRpc()
    {
        PlayerMode nextMode = _currentMode.Value switch
        {
            PlayerMode.Normal => PlayerMode.Combat,
            PlayerMode.Combat => PlayerMode.Cooking,
            PlayerMode.Cooking => PlayerMode.Normal,
            _ => PlayerMode.Normal
        };

        _currentMode.Value = nextMode;
    }

    public void PerformAction()
    {
        if (!IsOwner) return;

        switch (CurrentMode)
        {
            case PlayerMode.Normal:
                // В обычном режиме ЛКМ может быть попрошайничеством или взаимодействием
                _playerInteraction.Interact(this); // Предполагая, что Interact теперь принимает PlayerController
                break;
            case PlayerMode.Combat:
                _playerSkills.UsePrimarySkill(); // Атака
                break;
            case PlayerMode.Cooking:
                // Использование кухонного инструмента в руке
                Debug.Log("Performing cooking action...");
                break;
        }
    }

    public void ConsumeItem(int inventoryIndex)
    {
        if (!IsOwner) return;
        _playerInventory.ConsumeItem(inventoryIndex);
    }
}