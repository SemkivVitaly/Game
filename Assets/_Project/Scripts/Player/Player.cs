using UnityEngine;
using Unity.Netcode;

// Этот компонент является центральной точкой доступа к другим компонентам игрока.
[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(CharacterStats))]
[RequireComponent(typeof(InventoryManager))]
public class Player : NetworkBehaviour
{
    public static Player LocalInstance { get; private set; }

    public PlayerController Controller { get; private set; }
    public CharacterStats Stats { get; private set; }
    public InventoryManager Inventory { get; private set; }
    public EquipmentManager Equipment { get; private set; }
    public SkillManager Skills { get; private set; }
    public CookingManager Cooking { get; private set; }
    public RestaurantManager Restaurant { get; private set; }

    private void Awake()
    {
        Controller = GetComponent<PlayerController>();
        Stats = GetComponent<CharacterStats>();
        Inventory = GetComponent<InventoryManager>();
        Equipment = GetComponent<EquipmentManager>();
        Skills = GetComponent<SkillManager>();
        Cooking = GetComponent<CookingManager>();
        Restaurant = GetComponent<RestaurantManager>();
    }

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            LocalInstance = this;
        }
    }
}