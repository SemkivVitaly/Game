using UnityEngine;
using UnityEngine.UI;
using Steamworks;

// UI элемент для отображения информации о лобби.
public class LobbyEntryUI : MonoBehaviour
{
    [SerializeField] private Text lobbyNameText;
    [SerializeField] private Text playerCountText;
    [SerializeField] private Button joinButton;
    
    private CSteamID lobbyId;
    private LobbyMenuManager lobbyMenuManager;

    private void Start()
    {
        if (joinButton != null)
            joinButton.onClick.AddListener(OnJoinButtonClicked);
    }

    public void Setup(CSteamID lobbyId, LobbyMenuManager lobbyMenuManager)
    {
        this.lobbyId = lobbyId;
        this.lobbyMenuManager = lobbyMenuManager;
        
        // Get lobby information
        string lobbyName = SteamMatchmaking.GetLobbyData(lobbyId, "LobbyName");
        if (string.IsNullOrEmpty(lobbyName))
            lobbyName = "Game Lobby";
            
        int memberCount = SteamMatchmaking.GetNumLobbyMembers(lobbyId);
        int maxMembers = SteamLobbyManager.Instance.GetLobbyMaxMembers(lobbyId);
        
        // Update UI
        if (lobbyNameText != null)
            lobbyNameText.text = lobbyName;
            
        if (playerCountText != null)
            playerCountText.text = $"{memberCount}/{maxMembers}";
    }

    private void OnJoinButtonClicked()
    {
        if (lobbyMenuManager != null && lobbyId.IsValid())
        {
            lobbyMenuManager.JoinLobby(lobbyId);
        }
    }
}