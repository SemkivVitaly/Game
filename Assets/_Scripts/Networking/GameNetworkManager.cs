using Unity.Netcode;
using UnityEngine;
using Steamworks;
using Unity.Netcode.Transports.UTP;

namespace BumStorane.Networking
{
    public class GameNetworkManager : MonoBehaviour
    {
        public static GameNetworkManager Instance { get; private set; }

        private UnityTransport _transport;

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

        private void Start()
        {
            // Получение транспорта в Start() гарантирует, что NetworkManager.Singleton инициализирован.
            // Обращение к нему в Awake() может привести к NullReferenceException из-за порядка выполнения скриптов.
            if (NetworkManager.Singleton != null)
            {
                _transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            }
            else
            {
                Debug.LogError("NetworkManager.Singleton не найден!");
            }
        }

        public bool StartHost()
        {
            if (_transport == null)
            {
                Debug.LogError("UnityTransport не найден!");
                return false;
            }

            // Use SetServerRelayData for hosting via Steam Relay. It takes a ulong.
            _transport.SetServerRelayData(SteamUser.GetSteamID().m_SteamID);

            if (NetworkManager.Singleton.StartHost())
            {
                Debug.Log("Host started successfully via Steam Relay!");
                return true;
            }
            else
            {
                Debug.LogError("Failed to start host!");
                return false;
            }
        }

        public void StartClient(CSteamID hostSteamId)
        {
            if (_transport == null)
            {
                Debug.LogError("UnityTransport не найден!");
                return;
            }
            
            // Use SetClientRelayData for connecting to a host via Steam Relay. It takes a ulong.
            _transport.SetClientRelayData(hostSteamId.m_SteamID);

            if (NetworkManager.Singleton.StartClient())
            {
                Debug.Log($"Connecting to host {hostSteamId} via Steam Relay...");
            }
            else
            {
                Debug.LogError("Failed to start client!");
            }
        }
    }
}
