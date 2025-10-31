using System.Collections;
using System.Linq;
using UnityEngine;
using Unity.Netcode;
using BumStorane.Items;

// A data structure for defining a loot tier. More scalable than separate arrays.
[System.Serializable]
public struct LootTier
{
    public string tierName;
    public ItemSO[] items;
    [Tooltip("The chance weight for this tier. Higher values are more common.")]
    public float chanceWeight;
}

public class FishingMinigame : NetworkBehaviour, IInteractable
{
    [Header("Configuration")]
    [SerializeField]
    [Tooltip("The minimum time to wait for a fish to bite.")]
    private float minFishTime = 5f;
    [SerializeField]
    [Tooltip("The maximum time to wait for a fish to bite.")]
    private float maxFishTime = 15f;
    [SerializeField]
    [Tooltip("The time window in seconds the player has to react.")]
    private float reactionTimeWindow = 2f;
    [SerializeField]
    [Tooltip("Cooldown in seconds after a fishing attempt (success or fail).")]
    private float fishingCooldown = 1.5f;
    
    [Header("Loot Table")]
    [SerializeField] private LootTier[] lootTiers;
    
    // A simple enum for robust state management.
    private enum FishingState { Idle, WaitingForBite, ReactionRequired, Cooldown }
    
    // NetworkVariables sync state from server to clients. Only the server can change them.
    private readonly NetworkVariable<FishingState> _currentState = new(FishingState.Idle);
    private readonly NetworkVariable<ulong> _currentInteractorId = new();
    private Coroutine _fishingCoroutine;
    
    #region IInteractable Implementation
    public string GetInteractionPrompt()
    {
        // Use the synced network state to show the correct prompt on all clients.
        switch (_currentState.Value)
        {
            case FishingState.Idle:
                return "Start Fishing";
            case FishingState.ReactionRequired:
                return "Fish Biting! (Press Interact)";
            case FishingState.WaitingForBite:
                return "Fishing...";
            case FishingState.Cooldown:
                return "Waiting...";
            default:
                return "";
        }
    }
    
    public void Interact(PlayerInteraction interactor)
    {
        // An interaction is a client-side action. We must tell the server about it.
        // We pass the interactor's NetworkObjectId so the server knows who is fishing.
        RequestStartFishingServerRpc(interactor.NetworkObject.OwnerClientId);
    }
    #endregion
    
    private void Update()
    {
        // The only thing the client needs to do in Update is check for input at the right time.
        if (!IsOwner) return; // This check isn't strictly necessary here but is good practice.
        
        // Only the player who started the interaction can attempt to catch the fish.
        if (_currentState.Value == FishingState.ReactionRequired && _currentInteractorId.Value == NetworkManager.Singleton.LocalClientId)
        {
            // Using a generic "Interact" button is better than a hardcoded key.
            // Replace with your actual input system call.
            if (Input.GetKeyDown(KeyCode.E))
            {
                AttemptCatchServerRpc();
            }
        }
    }
    
    #region Server-Side Logic (RPCs)
    [ServerRpc(RequireOwnership = false)]
    private void RequestStartFishingServerRpc(ulong clientId)
    {
        // SERVER-SIDE: Validate if the player can start fishing.
        if (_currentState.Value != FishingState.Idle)
        {
            // Already in use, deny the request.
            return;
        }
        
        // Start the fishing process on the server.
        _currentInteractorId.Value = clientId;
        _fishingCoroutine = StartCoroutine(FishingSequence());
    }
    
    [ServerRpc(RequireOwnership = false)]
    private void AttemptCatchServerRpc(ServerRpcParams rpcParams = default)
    {
        // SERVER-SIDE: Validate the catch attempt.
        // Ensure the sender is the one who is supposed to be fishing.
        if (_currentState.Value != FishingState.ReactionRequired || rpcParams.Receive.SenderClientId != _currentInteractorId.Value)
        {
            return;
        }
        
        // Player succeeded. Stop the coroutine and process the catch.
        if (_fishingCoroutine != null)
        {
            StopCoroutine(_fishingCoroutine);
        }
        ProcessCatch(rpcParams.Receive.SenderClientId);
        
        // Start cooldown
        StartCoroutine(CooldownSequence());
    }
    #endregion
    
    #region Server-Side Coroutines
    private IEnumerator FishingSequence()
    {
        // --- Waiting Phase ---
        _currentState.Value = FishingState.WaitingForBite;
        float waitTime = Random.Range(minFishTime, maxFishTime);
        yield return new WaitForSeconds(waitTime);
        
        // --- Reaction Phase ---
        _currentState.Value = FishingState.ReactionRequired;
        
        // The ClientRpc tells the specific client to show a visual/audio cue.
        NotifyFishBitingClientRpc(new ClientRpcParams 
        { 
            Send = new ClientRpcSendParams 
            { 
                TargetClientIds = new[] { _currentInteractorId.Value } 
            } 
        });
        
        yield return new WaitForSeconds(reactionTimeWindow);
        
        // --- Failure Phase ---
        // If the coroutine is still running, it means the player was too slow.
        Debug.Log("Player was too slow. Fish escaped.");
        ShowResultClientRpc(false, "The fish got away!", new ClientRpcParams 
        { 
            Send = new ClientRpcSendParams 
            { 
                TargetClientIds = new[] { _currentInteractorId.Value } 
            } 
        });
        
        // Start cooldown
        StartCoroutine(CooldownSequence());
    }
    
    private IEnumerator CooldownSequence()
    {
        _currentState.Value = FishingState.Cooldown;
        yield return new WaitForSeconds(fishingCooldown);
        _currentState.Value = FishingState.Idle;
        _currentInteractorId.Value = 0; // Reset interactor
    }
    #endregion
    
    #region Server-Side Catch Logic
    private void ProcessCatch(ulong ownerClientId)
    {
        // SERVER-SIDE: Determine loot based on the defined loot table.
        float totalWeight = lootTiers.Sum(t => t.chanceWeight);
        float randomRoll = Random.Range(0, totalWeight);
        ItemSO caughtFish = null;
        
        foreach (var tier in lootTiers)
        {
            if (randomRoll <= tier.chanceWeight)
            {
                if(tier.items.Length > 0)
                {
                    caughtFish = tier.items[Random.Range(0, tier.items.Length)];
                }
                break;
            }
            randomRoll -= tier.chanceWeight;
        }
        
        if (caughtFish != null)
        {
            Debug.Log($"Server: Player {ownerClientId} caught a {caughtFish.itemName}.");
            // TODO: Add item to the player's server-authoritative inventory here.
            
            // Notify the client of their success.
            ShowResultClientRpc(true, $"You caught a {caughtFish.itemName}!", new ClientRpcParams 
            { 
                Send = new ClientRpcSendParams 
                { 
                    TargetClientIds = new[] { ownerClientId } 
                } 
            });
        }
        else
        {
            Debug.Log($"Server: Player {ownerClientId} succeeded but loot table returned null.");
            ShowResultClientRpc(false, "The line snapped!", new ClientRpcParams 
            { 
                Send = new ClientRpcSendParams 
                { 
                    TargetClientIds = new[] { ownerClientId } 
                } 
            });
        }
    }
    #endregion
    
    #region Client-Side Notifications (RPCs)
    [ClientRpc]
    private void NotifyFishBitingClientRpc(ClientRpcParams clientRpcParams = default)
    {
        // This runs on a specific client.
        // Play a sound, show a UI prompt, etc.
        Debug.Log("CLIENT: A fish is biting! React now!");
        // Example: UIManager.Instance.ShowFishingPrompt();
    }
    
    [ClientRpc]
    private void ShowResultClientRpc(bool success, string message, ClientRpcParams clientRpcParams = default)
    {
        // This runs on a specific client to tell them the result.
        Debug.Log($"CLIENT: Result: {message}");
        // Example: UIManager.Instance.ShowFishingResult(success, message);
    }
    #endregion
}
