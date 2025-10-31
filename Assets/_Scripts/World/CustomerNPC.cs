using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Components;
using System.Collections;

/// <summary>
/// Manages the lifecycle of a customer NPC, from entering the restaurant to leaving.
/// This component is server-authoritative; all logic is executed on the server.
/// </summary>
[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(NetworkTransform))]
public class CustomerNPC : NetworkBehaviour
{
    private const float WAYPOINT_ARRIVAL_THRESHOLD = 0.1f;
    private const int UNHAPPY_SATISFACTION_PENALTY = -5;

    [Header("Customer Settings")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float orderingTime = 3f;
    [SerializeField] private float patience = 30f;
    [SerializeField] private Vector2 eatingTimeRange = new Vector2(10f, 20f);
    [SerializeField] private Vector2 orderValueRange = new Vector2(10f, 50f);
    [SerializeField] private Vector2 happySatisfactionRange = new Vector2(1, 5);

    [Header("References")]
    [SerializeField] private Transform[] waypoints;

    // REASON: State is a NetworkVariable to sync animations/behavior across clients.
    private readonly NetworkVariable<CustomerState> _state = new NetworkVariable<CustomerState>(CustomerState.Approaching, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    private bool _isSeated = false;

    private enum CustomerState
    {
        Approaching,
        WaitingInQueue,
        Ordering,
        Eating,
        Leaving
    }

    /// <summary>
    /// Called by an external manager (e.g., RestaurantManager) to signal that the customer has been seated.
    /// This progresses the customer's state from WaitingInQueue to Ordering.
    /// </summary>
    public void OnSeated()
    {
        if (!IsServer) return;
        _isSeated = true;
    }

    public override void OnNetworkSpawn()
    {
        if (waypoints.Length > 0 && waypoints[0] != null)
        {
            transform.position = waypoints[0].position;
        }

        // REASON: Server-authoritative logic. Only the server runs the behavior coroutine.
        if (IsServer)
        {
            StartCoroutine(CustomerLifecycleCoroutine());
        }
    }

    private IEnumerator CustomerLifecycleCoroutine()
    {
        // --- Approaching State ---
        _state.Value = CustomerState.Approaching;
        yield return StartCoroutine(MoveAlongWaypoints());

        RestaurantManager.Instance?.AddCustomerToQueue(this);

        // --- Waiting State ---
        _state.Value = CustomerState.WaitingInQueue;
        float patienceEndTime = Time.time + patience;

        // Wait until the customer is seated OR their patience runs out.
        // This is more efficient than checking every frame in a while loop.
        yield return new WaitUntil(() => _isSeated || Time.time >= patienceEndTime);

        if (!_isSeated) // Patience ran out before being seated
        {
            Leave(UNHAPPY_SATISFACTION_PENALTY, "left unhappy due to impatience!");
            yield break; // Stop the coroutine
        }

        // --- Ordering State ---
        _state.Value = CustomerState.Ordering;
        yield return new WaitForSeconds(orderingTime);

        // --- Eating State ---
        ProcessOrder();
        _state.Value = CustomerState.Eating;
        float eatingTime = Random.Range(eatingTimeRange.x, eatingTimeRange.y);
        yield return new WaitForSeconds(eatingTime);

        // --- Leaving State ---
        int satisfaction = (int)Random.Range(happySatisfactionRange.x, happySatisfactionRange.y);
        Leave(satisfaction, "left happy.");
    }

    private IEnumerator MoveAlongWaypoints()
    {
        if (waypoints == null || waypoints.Length == 0)
        {
            Debug.LogWarning("CustomerNPC has no waypoints assigned.", this);
            yield break;
        }

        // REASON: Using a squared distance check is more performant (avoids sqrt).
        float sqrArrivalThreshold = WAYPOINT_ARRIVAL_THRESHOLD * WAYPOINT_ARRIVAL_THRESHOLD;

        foreach (Transform waypoint in waypoints)
        {
            if (waypoint == null)
            {
                Debug.LogError("A waypoint in the CustomerNPC path is null.", this);
                continue; // Skip null waypoints
            }

            Vector3 targetPosition = waypoint.position;
            while (Vector3.SqrMagnitude(targetPosition - transform.position) > sqrArrivalThreshold)
            {
                Vector3 direction = (targetPosition - transform.position).normalized;
                // REASON: Directly moving the transform is simple and effective for non-physics objects.
                // NetworkTransform will handle syncing this to clients.
                transform.position += direction * walkSpeed * Time.deltaTime;
                yield return null; // Wait for the next frame
            }
        }
    }

    private void ProcessOrder()
    {
        if (RestaurantManager.Instance == null) return;

        float orderValue = Random.Range(orderValueRange.x, orderValueRange.y);
        RestaurantManager.Instance.AddDailyIncome(orderValue);
    }

    /// <summary>
    /// Handles the logic for a customer leaving, happy or not.
    /// </summary>
    /// <param name="satisfactionChange">The amount of satisfaction to add.</param>
    /// <param name="reason">A debug message explaining why the customer left.</param>
    private void Leave(int satisfactionChange, string reason)
    {
        Debug.Log($"Customer {NetworkObjectId} {reason}");

        if (RestaurantManager.Instance != null)
        {
            RestaurantManager.Instance.AddCustomerSatisfaction(satisfactionChange);
            // The manager should handle removing from its own queue/lists.
            RestaurantManager.Instance.OnCustomerLeaving(this);
        }

        DespawnObject();
    }

    private void DespawnObject()
    {
        // REASON: This is the correct way to destroy a networked object.
        // It ensures server and all clients remove the object correctly.
        if (IsServer)
        {
            NetworkObject.Despawn();
        }
    }
}
