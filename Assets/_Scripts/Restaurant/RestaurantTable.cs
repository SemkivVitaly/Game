using UnityEngine;

// Defines the possible states of a restaurant table.
public enum TableState
{
    Empty,
    WaitingToOrder,
    WaitingForFood
}

public class RestaurantTable : MonoBehaviour, IInteractable
{
    [Header("Configuration")]
    [SerializeField] private float initialPatience = 100f;
    [SerializeField] private float patienceDecayRate = 1f;
    [SerializeField] private int moneyOnServe = 50;
    [SerializeField] private int reputationOnServe = 5;
    [SerializeField] private int reputationOnLeave = -10;

    [Header("Component References")]
    [SerializeField] private GameObject[] foodPlates; // Visual representations of food
    [SerializeField] private ParticleSystem customerEffect;
    [SerializeField] private RestaurantManager restaurantManager;

    // Public properties for other scripts to read the state, but not change it.
    public TableState CurrentState { get; private set; } = TableState.Empty;
    public float CurrentPatience { get; private set; }
    public int OrderID { get; private set; } = -1;

    private void Awake()
    {
        // A null check to ensure dependencies are set up correctly in the Inspector.
        if (restaurantManager == null)
        {
            Debug.LogError($"RestaurantManager not assigned on {gameObject.name}", this);
        }
    }

    private void Start()
    {
        ResetTableState();
    }

    private void Update()
    {
        // Only run the patience logic when a customer is waiting for food.
        if (CurrentState == TableState.WaitingForFood)
        {
            CurrentPatience -= Time.deltaTime * patienceDecayRate;
            if (CurrentPatience <= 0)
            {
                CustomerLeaves(false); // Customer ran out of patience.
            }
        }
    }

    public string GetInteractionPrompt()
    {
        switch (CurrentState)
        {
            case TableState.Empty:
                return "Seat Customer";
            case TableState.WaitingToOrder:
                return "Take Order";
            case TableState.WaitingForFood:
                return "Serve Food";
            default:
                return string.Empty;
        }
    }

    public void Interact(PlayerInteraction interactor)
    {
        switch (CurrentState)
        {
            case TableState.Empty:
                SeatCustomer();
                break;
            case TableState.WaitingToOrder:
                TakeOrder();
                break;
            case TableState.WaitingForFood:
                ServeFood(interactor);
                break;
        }
    }

    private void SeatCustomer()
    {
        CurrentState = TableState.WaitingToOrder;
        CurrentPatience = initialPatience;
        Debug.Log("Customer seated. Waiting to order.");

        if (customerEffect != null) customerEffect.Play();
    }

    private void TakeOrder()
    {
        // In a real game, this might open a UI or be more complex.
        OrderID = Random.Range(0, foodPlates.Length); // Example: Order corresponds to a plate index.
        CurrentState = TableState.WaitingForFood;
        Debug.Log($"Order taken! Customer wants order ID: {OrderID}");
    }

    private void ServeFood(PlayerInteraction interactor)
    {
        // A proper implementation would check the player's inventory against the OrderID.
        // bool hasCorrectFood = interactor.HeldItem.ID == this.OrderID;
        bool hasCorrectFood = true; // Placeholder for demonstration

        if (hasCorrectFood)
        {
            Debug.Log("Correct food served!");
            restaurantManager?.AddMoney(moneyOnServe);
            restaurantManager?.AddReputation(reputationOnServe);
            CustomerLeaves(true);
        }
        else
        {
            Debug.Log("Wrong food served!");
            // Optionally, apply a penalty for wrong food.
        }
    }

    private void CustomerLeaves(bool happy)
    {
        if (happy)
        {
            Debug.Log("Customer left happy.");
        }
        else
        {
            Debug.Log("Customer left unhappy due to impatience.");
            restaurantManager?.AddReputation(reputationOnLeave);
        }

        ResetTableState();
    }

    private void ResetTableState()
    {
        CurrentState = TableState.Empty;
        OrderID = -1;
        CurrentPatience = initialPatience;
        HideAllPlates();
    }

    private void HideAllPlates()
    {
        foreach (var plate in foodPlates)
        {
            if (plate != null) plate.SetActive(false);
        }
    }
}