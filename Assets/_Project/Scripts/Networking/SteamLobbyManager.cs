using UnityEngine;
using Steamworks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using System.Collections.Generic;
using Unity.Collections;

// Управляет созданием, поиском и подключением к лобби Steam.
public class SteamLobbyManager : MonoBehaviour
{
    public static SteamLobbyManager Instance { get; private set; }

    [Header("Network Settings")]
    [SerializeField] private UnityTransport transport;
    
    protected Callback<LobbyCreated_t> lobbyCreated;
    protected Callback<GameLobbyJoinRequested_t> gameLobbyJoinRequested;
    protected Callback<LobbyEnter_t> lobbyEntered;
    protected Callback<LobbyMatchList_t> lobbyMatchList;

    private const string HOST_ADDRESS_KEY = "HostAddress";
    private const string LOBBY_NAME_KEY = "LobbyName";
    private const string MAX_PLAYERS_KEY = "MaxPlayers";
    private const string CURRENT_PLAYERS_KEY = "CurrentPlayers";
    private const string PASSWORD_REQUIRED_KEY = "PasswordRequired";
    private const string PASSWORD_KEY = "LobbyPassword";
    
    public List<CSteamID> availableLobbies = new List<CSteamID>();
    private CSteamID currentLobbyId = new CSteamID();
    private bool isHost = false;

    private void Awake() 
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        // Get the transport component if not assigned
        if (transport == null && NetworkManager.Singleton != null)
        {
            transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        }
    }

    private void Start()
    {
        if (!Steamworks.SteamAPI.Init()) 
        {
            Debug.LogError("Failed to initialize Steam API");
            return;
        }

        lobbyCreated = Callback<LobbyCreated_t>.Create(OnLobbyCreated);
        gameLobbyJoinRequested = Callback<GameLobbyJoinRequested_t>.Create(OnGameLobbyJoinRequested);
        lobbyEntered = Callback<LobbyEnter_t>.Create(OnLobbyEntered);
        lobbyMatchList = Callback<LobbyMatchList_t>.Create(OnLobbyMatchList);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
        
        if (Steamworks.SteamAPI.IsSteamRunning())
        {
            if (currentLobbyId.IsValid())
            {
                SteamMatchmaking.LeaveLobby(currentLobbyId);
            }
            Steamworks.SteamAPI.Shutdown();
        }
    }

    public void HostLobby(string lobbyName = "Game Lobby", bool isPrivate = false, string password = "")
    {
        isHost = true;
        
        // Store lobby settings for use in OnLobbyCreated callback
        PlayerPrefs.SetString("PendingLobbyName", lobbyName);
        PlayerPrefs.SetInt("PendingLobbyPrivate", isPrivate ? 1 : 0);
        PlayerPrefs.SetString("PendingLobbyPassword", password);
        PlayerPrefs.Save();
        
        // Create lobby with appropriate type
        ELobbyType lobbyType = isPrivate ? ELobbyType.k_ELobbyTypePrivate : ELobbyType.k_ELobbyTypePublic;
        SteamMatchmaking.CreateLobby(lobbyType, 4);
    }

    public void FindLobbies()
    {
        availableLobbies.Clear();
        SteamMatchmaking.AddRequestLobbyListResultCountFilter(50);
        SteamMatchmaking.RequestLobbyList();
    }

    public void JoinLobby(CSteamID lobbyId)
    {
        SteamMatchmaking.JoinLobby(lobbyId);
    }

    private void OnLobbyCreated(LobbyCreated_t callback)
    {
        if (callback.m_eResult != EResult.k_EResultOK) 
        {
            Debug.LogError($"Failed to create lobby: {callback.m_eResult}");
            return;
        }

        currentLobbyId = new CSteamID(callback.m_ulSteamIDLobby);
        
        // Retrieve lobby settings
        string lobbyName = PlayerPrefs.GetString("PendingLobbyName", "Game Lobby");
        bool isPrivate = PlayerPrefs.GetInt("PendingLobbyPrivate", 0) == 1;
        string password = PlayerPrefs.GetString("PendingLobbyPassword", "");
        
        // Set lobby data
        SteamMatchmaking.SetLobbyData(currentLobbyId, LOBBY_NAME_KEY, lobbyName);
        SteamMatchmaking.SetLobbyData(currentLobbyId, MAX_PLAYERS_KEY, "4");
        SteamMatchmaking.SetLobbyData(currentLobbyId, CURRENT_PLAYERS_KEY, "1");
        SteamMatchmaking.SetLobbyData(currentLobbyId, HOST_ADDRESS_KEY, SteamUser.GetSteamID().ToString());
        
        // Set password data if needed
        if (isPrivate && !string.IsNullOrEmpty(password))
        {
            SteamMatchmaking.SetLobbyData(currentLobbyId, PASSWORD_REQUIRED_KEY, "true");
            // Note: In a real implementation, you would not store the password directly
            // This is just for demonstration purposes
        }
        else
        {
            SteamMatchmaking.SetLobbyData(currentLobbyId, PASSWORD_REQUIRED_KEY, "false");
        }

        // Start hosting
        if (transport != null)
        {
            transport.SetConnectionData("0.0.0.0", 7777, "0.0.0.0");
        }
        
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.StartHost();
        }
    }

    private void OnGameLobbyJoinRequested(GameLobbyJoinRequested_t callback)
    {
        SteamMatchmaking.JoinLobby(callback.m_steamIDLobby);
    }

    private void OnLobbyEntered(LobbyEnter_t callback)
    {
        currentLobbyId = new CSteamID(callback.m_ulSteamIDLobby);
        
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer) 
        {
            // We're the host, no need to connect
            return;
        }

        // We're a client, connect to the host
        string hostSteamIdStr = SteamMatchmaking.GetLobbyData(currentLobbyId, HOST_ADDRESS_KEY);
        
        if (string.IsNullOrEmpty(hostSteamIdStr))
        {
            Debug.LogError("Host address not found in lobby data");
            return;
        }

        if (ulong.TryParse(hostSteamIdStr, out ulong hostSteamId))
        {
            // Configure transport for Steam networking
            if (transport != null)
            {
                transport.SetConnectionData("127.0.0.1", 7777); // Local address for client
                // Note: For actual Steam networking, you would need to use SteamNetworkingSocketsTransport
                // But for now we'll use UTP with Steam lobby discovery
            }
            
            if (NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.StartClient();
            }
        }
        else
        {
            Debug.LogError("Failed to parse host Steam ID");
        }
    }

    private void OnLobbyMatchList(LobbyMatchList_t callback)
    {
        availableLobbies.Clear();
        for (int i = 0; i < callback.m_nLobbiesMatching; i++)
        {
            CSteamID lobbyId = SteamMatchmaking.GetLobbyByIndex(i);
            availableLobbies.Add(lobbyId);
        }
        // Here you would update the UI with the list of lobbies
        Debug.Log($"Found {availableLobbies.Count} lobbies");
    }
    
    public void LeaveLobby()
    {
        if (currentLobbyId.IsValid())
        {
            SteamMatchmaking.LeaveLobby(currentLobbyId);
            currentLobbyId = new CSteamID(); // Creates an invalid CSteamID
        }
    }
    
    public string GetLobbyName(CSteamID lobbyId)
    {
        return SteamMatchmaking.GetLobbyData(lobbyId, LOBBY_NAME_KEY);
    }
    
    public int GetLobbyMemberCount(CSteamID lobbyId)
    {
        return SteamMatchmaking.GetNumLobbyMembers(lobbyId);
    }
    
    public int GetLobbyMaxMembers(CSteamID lobbyId)
    {
        string maxPlayersStr = SteamMatchmaking.GetLobbyData(lobbyId, MAX_PLAYERS_KEY);
        if (int.TryParse(maxPlayersStr, out int maxPlayers))
        {
            return maxPlayers;
        }
        return 4; // Default value
    }
}