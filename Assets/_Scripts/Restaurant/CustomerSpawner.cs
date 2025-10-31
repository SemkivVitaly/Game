using UnityEngine;
using Unity.Netcode;

public class CustomerSpawner : NetworkBehaviour
{
    [Header("Spawning Settings")]
    public GameObject customerPrefab;
    public float spawnInterval = 10f;
    public int maxCustomers = 20;
    public Transform spawnPoint;
    public Transform[] customerWaypoints;
    
    [Header("References")]
    public RestaurantManager restaurantManager;
    
    private float spawnTimer = 0f;
    private int currentCustomerCount = 0;
    
    private void Update()
    {
        if (!IsServer) return;
        
        spawnTimer += Time.deltaTime;
        
        if (spawnTimer >= spawnInterval && currentCustomerCount < maxCustomers)
        {
            SpawnCustomer();
            spawnTimer = 0f;
        }
    }
    
    private void SpawnCustomer()
    {
        if (customerPrefab == null || spawnPoint == null) return;
        
        GameObject customerObject = Instantiate(customerPrefab, spawnPoint.position, spawnPoint.rotation);
        customerObject.GetComponent<NetworkObject>().Spawn();
        
        CustomerNPC customer = customerObject.GetComponent<CustomerNPC>();
        if (customer != null)
        {
            customer.waypoints = customerWaypoints;
            customer.restaurantManager = restaurantManager;
        }
        
        currentCustomerCount++;
        
        // Subscribe to customer destruction event
        StartCoroutine(WaitForCustomerDestruction(customerObject));
    }
    
    private System.Collections.IEnumerator WaitForCustomerDestruction(GameObject customer)
    {
        // Wait until the customer is destroyed
        while (customer != null)
        {
            yield return null;
        }
        
        currentCustomerCount = Mathf.Max(0, currentCustomerCount - 1);
    }
}