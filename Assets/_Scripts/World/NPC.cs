using UnityEngine;
using Unity.Netcode;

/// <summary>
/// Manages an NPC's state and interaction in a networked environment.
/// Interaction is server-authoritative to ensure state is synchronized for all clients.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class NPC : NetworkBehaviour, IInteractable
{
    [Header("NPC Settings")]
    [SerializeField] private string npcName = "NPC";
    [SerializeField] private string[] dialogueLines;

    [Header("NPC Components")]
    [SerializeField] private ParticleSystem interactionEffect;
    [SerializeField] private AudioClip interactionSound;

    // Server-authoritative state for the current dialogue index.
    private int currentDialogueIndex = 0;
    private AudioSource audioSource;
    private string cachedInteractionPrompt;

    private void Awake()
    {
        // Cache component references in Awake for reliability.
        audioSource = GetComponent<AudioSource>();

        // Cache the prompt string to avoid generating garbage every time it's requested.
        cachedInteractionPrompt = $"Talk to {npcName}";
    }

    #region IInteractable Implementation

    public string GetInteractionPrompt()
    {
        return cachedInteractionPrompt;
    }

    public void Interact(PlayerInteraction interactor)
    {
        // A client requests to interact. We must ask the server to perform the action.
        // This check ensures only the local player can trigger their own interaction RPC.
        if (!interactor.IsOwner) return;
        
        InteractServerRpc();
    }

    #endregion

    #region Networking

    [ServerRpc(RequireOwnership = false)]
    private void InteractServerRpc(ServerRpcParams rpcParams = default)
    {
        // This code runs ONLY on the server.
        if (dialogueLines.Length == 0) return;

        // The server determines the correct dialogue line and updates its internal state.
        string dialogue = dialogueLines[currentDialogueIndex];
        currentDialogueIndex = (currentDialogueIndex + 1) % dialogueLines.Length;

        // The server then tells all clients to display the dialogue and play the associated effects.
        ShowDialogueClientRpc(dialogue);
    }

    [ClientRpc]
    private void ShowDialogueClientRpc(string dialogue)
    {
        // This code runs on ALL clients, ensuring a synchronized experience.
        
        // Show dialogue in UI. UIManager should be a singleton or otherwise accessible.
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowDialogue(npcName, dialogue);
        }

        // Play interaction effect.
        if (interactionEffect != null)
        {
            interactionEffect.Play();
        }

        // Play interaction sound.
        if (interactionSound != null)
        {
            audioSource.PlayOneShot(interactionSound);
        }
    }

    #endregion
}