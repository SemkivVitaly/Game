using Steamworks;
using System;
using UnityEngine;

namespace BumStorane.Networking
{
    /// <summary>
    /// A data structure to hold information about a Steam lobby for UI and management.
    /// </summary>
    public struct Lobby
    {
        public CSteamID Id;
        public string Name;
        public CSteamID Owner;
        public int MemberCount;
        public int MaxMembers;

        public Lobby(CSteamID id)
        {
            Id = id;
            // It's common to store the lobby name in the lobby metadata with the key "name".
            Name = SteamMatchmaking.GetLobbyData(id, "name"); 
            Owner = SteamMatchmaking.GetLobbyOwner(id);
            MemberCount = SteamMatchmaking.GetNumLobbyMembers(id);
            MaxMembers = SteamMatchmaking.GetLobbyMemberLimit(id);
        }
    }

    public class SteamLobbyManager : MonoBehaviour
    {
        public static SteamLobbyManager Instance { get; private set; }

        public CSteamID CurrentLobby { get; private set; } = CSteamID.Nil;

        public event Action OnLobbyCreated;
        public event Action<CSteamID> OnLobbyJoined;
        public event Action OnLobbyLeft;
        public event Action<string> OnLobbyCreateFailed;
        public event Action<string> OnLobbyJoinFailed;

        // CallResults for async API calls
        private CallResult<LobbyCreated_t> m_LobbyCreatedCallResult;
        private CallResult<LobbyEnter_t> m_LobbyEnteredCallResult;

        // Callbacks for events from Steam
        protected Callback<GameLobbyJoinRequested_t> m_GameLobbyJoinRequested;
        protected Callback<LobbyChatUpdate_t> m_LobbyChatUpdate;
        protected Callback<LobbyDataUpdate_t> m_LobbyDataUpdate;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void OnEnable()
        {
            // It's crucial to ensure Steam is initialized before using any Steamworks API.
            if (!SteamAPI.IsSteamRunning()) 
            {
                Debug.LogError("Steam is not running. SteamLobbyManager will not function.");
                return;
            }

            m_LobbyCreatedCallResult = CallResult<LobbyCreated_t>.Create(OnLobbyCreatedResponse);
            m_LobbyEnteredCallResult = CallResult<LobbyEnter_t>.Create(OnLobbyEnteredResponse);

            m_GameLobbyJoinRequested = Callback<GameLobbyJoinRequested_t>.Create(OnGameLobbyJoinRequested);
            m_LobbyChatUpdate = Callback<LobbyChatUpdate_t>.Create(OnLobbyChatUpdate);
            m_LobbyDataUpdate = Callback<LobbyDataUpdate_t>.Create(OnLobbyDataUpdate);
        }

        private void OnDisable()
        {
            // Dispose of CallResults and unregister Callbacks to prevent memory leaks
            // and errors after the object is destroyed or disabled.
            m_LobbyCreatedCallResult?.Dispose();
            m_LobbyEnteredCallResult?.Dispose();
            m_GameLobbyJoinRequested?.Dispose();
            m_LobbyChatUpdate?.Dispose();
            m_LobbyDataUpdate?.Dispose();
        }

        public void CreateLobby(int maxPlayers, bool isPublic, string password = "")
        {
            ELobbyType lobbyType = isPublic ? ELobbyType.k_ELobbyTypePublic : ELobbyType.k_ELobbyTypeFriendsOnly;
            SteamAPICall_t handle = SteamMatchmaking.CreateLobby(lobbyType, maxPlayers);
            m_LobbyCreatedCallResult.Set(handle);
        }

        private void OnLobbyCreatedResponse(LobbyCreated_t callback, bool ioFailure)
        {
            if (ioFailure || callback.m_eResult != EResult.k_EResultOK)
            {
                OnLobbyCreateFailed?.Invoke($"Failed to create lobby. Result: {callback.m_eResult}");
                return;
            }

            CurrentLobby = new CSteamID(callback.m_ulSteamIDLobby);
            Debug.Log($"Lobby created! ID: {CurrentLobby}");

            // Set lobby data
            SteamMatchmaking.SetLobbyData(CurrentLobby, "OwnerName", SteamFriends.GetPersonaName());

            OnLobbyCreated?.Invoke();
            
            if (!GameNetworkManager.Instance.StartHost())
            {
                LeaveLobby();
                OnLobbyCreateFailed?.Invoke("Failed to initialize network host.");
            }
        }
        
        public void JoinLobby(CSteamID lobbyId)
        {
            if (lobbyId == CSteamID.Nil) return;
            SteamAPICall_t handle = SteamMatchmaking.JoinLobby(lobbyId);
            m_LobbyEnteredCallResult.Set(handle);
        }
        
        private void OnLobbyEnteredResponse(LobbyEnter_t callback, bool ioFailure)
        {
            if (ioFailure || callback.m_EChatRoomEnterResponse != (uint)EChatRoomEnterResponse.k_EChatRoomEnterResponseSuccess)
            {
                OnLobbyJoinFailed?.Invoke($"Failed to join lobby. Response: {(EChatRoomEnterResponse)callback.m_EChatRoomEnterResponse}");
                return;
            }

            CurrentLobby = new CSteamID(callback.m_ulSteamIDLobby);
            CSteamID owner = SteamMatchmaking.GetLobbyOwner(CurrentLobby);
            Debug.Log($"Entered lobby: {CurrentLobby}. Owner: {SteamFriends.GetFriendPersonaName(owner)}");
            
            OnLobbyJoined?.Invoke(CurrentLobby);
            
            if (SteamUser.GetSteamID() != owner)
            {
                GameNetworkManager.Instance.StartClient(owner);
            }
        }
        
        public void LeaveLobby()
        {
            if (CurrentLobby != CSteamID.Nil)
            {
                SteamMatchmaking.LeaveLobby(CurrentLobby);
                CurrentLobby = CSteamID.Nil;
                OnLobbyLeft?.Invoke();
            }
        }

        private void OnGameLobbyJoinRequested(GameLobbyJoinRequested_t callback)
        {
            Debug.Log($"Join request for lobby {callback.m_steamIDLobby} from {callback.m_steamIDFriend}");
            JoinLobby(callback.m_steamIDLobby);
        }

        private void OnLobbyChatUpdate(LobbyChatUpdate_t callback)
        {
            if (callback.m_ulSteamIDLobby != (ulong)CurrentLobby) return;

            CSteamID userChanged = new CSteamID(callback.m_ulSteamIDUserChanged);

            if ((callback.m_rgfChatMemberStateChange & (uint)EChatMemberStateChange.k_EChatMemberStateChangeEntered) != 0)
            {
                 Debug.Log($"Player {SteamFriends.GetFriendPersonaName(userChanged)} ({userChanged}) joined the lobby.");
            }
            if ((callback.m_rgfChatMemberStateChange & (uint)EChatMemberStateChange.k_EChatMemberStateChangeLeft) != 0)
            {
                 Debug.Log($"Player {SteamFriends.GetFriendPersonaName(userChanged)} ({userChanged}) left the lobby.");
                 // TODO: Handle player disconnect logic
            }
        }
        
        private void OnLobbyDataUpdate(LobbyDataUpdate_t callback)
        {
             if (callback.m_ulSteamIDLobby != (ulong)CurrentLobby) return;

             if (callback.m_bSuccess)
             {
                 Debug.Log($"Lobby data changed for {new CSteamID(callback.m_ulSteamIDLobby)}");
             }
        }
    }
}
